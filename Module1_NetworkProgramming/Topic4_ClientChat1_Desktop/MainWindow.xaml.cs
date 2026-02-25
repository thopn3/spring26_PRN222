using System.Net.Sockets;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Topic4_ClientChat1_Desktop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private TcpClient client;
        private NetworkStream stream;
        private bool isConnected = false;

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void ConnectButton_Click(object sender, RoutedEventArgs e)
        {
            if (!isConnected)
            {
                try
                {
                    string server = ServerIpTextBox.Text;
                    int port = int.Parse(PortTextBox.Text);
                    client = new TcpClient();
                    await client.ConnectAsync(server, port);
                    stream = client.GetStream();
                    isConnected = true;
                    ConnectButton.Content = "Disconnect";
                    ChatDisplay.AppendText("Connected to server.\n");
                    // Start receiving messages
                    _ = Task.Run(() => ReceiveMessages());
                }
                catch (Exception ex)
                {
                    ChatDisplay.AppendText($"Connection error: {ex.Message}\n");
                }
            }
            else
            {
                Disconnect();
            }
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            await SendMessage();
        }

        private async void MessageTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                await SendMessage();
            }
        }

        private async Task SendMessage()
        {
            if (!isConnected || string.IsNullOrWhiteSpace(MessageTextBox.Text))
                return;

            try
            {
                string message = MessageTextBox.Text;
                byte[] data = Encoding.ASCII.GetBytes(message);
                await stream.WriteAsync(data, 0, data.Length);
                ChatDisplay.AppendText($"Sent: {message}\n");
                ChatDisplay.ScrollToEnd();
                MessageTextBox.Clear();
            }
            catch (Exception ex)
            {
                ChatDisplay.AppendText($"Send error: {ex.Message}\n");
                Disconnect();
            }
        }

        private async void ReceiveMessages()
        {
            try
            {
                byte[] buffer = new byte[256];
                int bytesRead;
                while (isConnected && (bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                {
                    string message = Encoding.ASCII.GetString(buffer, 0, bytesRead);
                    Dispatcher.Invoke(() =>
                    {
                        ChatDisplay.AppendText($"Received: {message}\n");
                        ChatDisplay.ScrollToEnd();
                    });
                }
            }
            catch (Exception ex)
            {
                Dispatcher.Invoke(() =>
                {
                    ChatDisplay.AppendText($"Receive error: {ex.Message}\n");
                    Disconnect();
                });
            }
        }

        private void Disconnect()
        {
            if (isConnected)
            {
                isConnected = false;
                stream?.Close();
                client?.Close();
                ConnectButton.Content = "Connect";
                ChatDisplay.AppendText("Disconnected from server.\n");
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            Disconnect();
            base.OnClosed(e);
        }
    }
}