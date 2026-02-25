using System.Net;


WebRequest request = WebRequest.Create("https://vnexpress.net/");
request.Credentials = CredentialCache.DefaultCredentials;

HttpWebResponse response = (HttpWebResponse)request.GetResponse();
Console.WriteLine("Status code: "+ response.StatusDescription);
Console.WriteLine(new string('*', 50));

Stream stream = response.GetResponseStream();
StreamReader streamReader = new StreamReader(stream);
Console.WriteLine(streamReader.ReadToEnd());

stream.Close();
streamReader.Close();
response.Close();

