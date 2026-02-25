using System.Net;
using System.Net.Sockets;
using System.Text;

// Server nhận message từ Client và trả về cho Client sau khi chuyển thành UpperCase
#region Server<->Client
//class Program
//{
//    public static void Main()
//    {
//        string host = "127.0.0.1";
//        // Set TcpListener on port 13000
//        int port = 13000;
//        ExecuteServer(host, port);
//    }

//    private static void ProcessMessage(object parm)
//    {
//        string data;
//        int count;
//        try
//        {
//            TcpClient client = parm as TcpClient;
//            // Buffer for reading data
//            Byte[] bytes = new Byte[256];
//            // Get a stream object for reading and writing
//            NetworkStream stream = client.GetStream();
//            // Loop to receive all the data sent by the client.
//            while ((count = stream.Read(bytes, 0, bytes.Length)) != 0)
//            {
//                // Translate data bytes to a ASCII string.
//                data = System.Text.Encoding.ASCII.GetString(bytes, 0, count);
//                Console.WriteLine($"Received: {data} at {DateTime.Now:t}");
//                // Process the data sent by the client.
//                data = $"{data.ToUpper()}";
//                byte[] msg = System.Text.Encoding.ASCII.GetBytes(data);
//                // Send back a response.
//                stream.Write(msg, 0, msg.Length);
//                Console.WriteLine($"Sent: {data}");
//            }
//            // Shutdown and end connection
//            client.Close();
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"{ex.Message}");
//            Console.WriteLine("Waiting message...");
//        }
//    }


//    private static void ExecuteServer(string host, int port)
//    {
//        int Count = 0;
//        TcpListener server = null;

//        try
//        {
//            Console.Title = "Server Application";
//            IPAddress localAddr = IPAddress.Parse(host);
//            server = new TcpListener(localAddr, port);
//            // Start listening for client requests
//            server.Start();
//            Console.WriteLine("Waiting for a connection ...");
//            // Enter the listening loop
//            while (true)
//            {
//                TcpClient client = server.AcceptTcpClient();
//                Console.WriteLine($"Number of clients connected: {++Count}");
//                // Create a thread to receive and send message
//                Thread thread = new Thread(new ParameterizedThreadStart(ProcessMessage));
//                thread.Start(client);
//            }
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"Error: {ex.Message}");
//        }
//        finally
//        {
//            server.Stop();
//            Console.WriteLine("Server stopped! Press any key to exit.");
//        }
//        Console.ReadLine();
//    }
//}
#endregion

// Server nhận message và gửi cho các Clients trong danh sách Client đang kết nối
class Program
{
    private static readonly List<TcpClient> clients = new List<TcpClient>(); // Danh sách client đang kết nối

    public static void Main()
    {
        string host = "127.0.0.1";
        int port = 13000;
        ExecuteServer(host, port);
    }

    private static void ProcessMessage(object parm)
    {
        TcpClient client = parm as TcpClient;
        NetworkStream stream = null;
        try
        {
            stream = client.GetStream();
            byte[] bytes = new byte[256];
            int count;

            // Loop to receive all the data sent by the client.
            while ((count = stream.Read(bytes, 0, bytes.Length)) != 0)
            {
                // Translate data bytes to an ASCII string.
                string data = Encoding.ASCII.GetString(bytes, 0, count);
                Console.WriteLine($"Received: {data} at {DateTime.Now:t}");

                // Process the data (e.g., convert to uppercase)
                data = data.ToUpper();
                byte[] msg = Encoding.ASCII.GetBytes(data);

                // Broadcast the message to all other clients
                lock (clients) // Đảm bảo thread-safe khi truy cập danh sách clients
                {
                    foreach (var otherClient in clients)
                    {
                        if (otherClient != client && otherClient.Connected) // Không gửi lại cho client gửi
                        {
                            try
                            {
                                NetworkStream otherStream = otherClient.GetStream();
                                otherStream.Write(msg, 0, msg.Length);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error sending to a client: {ex.Message}");
                            }
                        }
                    }
                }
                Console.WriteLine($"Broadcasted: {data}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            // Remove client when it disconnects
            lock (clients)
            {
                clients.Remove(client);
                Console.WriteLine($"Client disconnected. Number of clients connected: {clients.Count}");
            }
            client.Close();
        }
    }

    private static void ExecuteServer(string host, int port)
    {
        TcpListener server = null;
        try
        {
            Console.Title = "Server Application";
            IPAddress localAddr = IPAddress.Parse(host);
            server = new TcpListener(localAddr, port);
            server.Start();
            Console.WriteLine("Waiting for a connection ...");

            // Enter the listening loop
            while (true)
            {
                TcpClient client = server.AcceptTcpClient();
                lock (clients)
                {
                    clients.Add(client); // Thêm client vào danh sách
                    Console.WriteLine($"Number of clients connected: {clients.Count}");
                }
                // Create a thread to handle client communication
                Thread thread = new Thread(new ParameterizedThreadStart(ProcessMessage));
                thread.Start(client);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            server?.Stop();
            Console.WriteLine("Server stopped! Press any key to exit.");
            Console.ReadLine();
        }
    }
}