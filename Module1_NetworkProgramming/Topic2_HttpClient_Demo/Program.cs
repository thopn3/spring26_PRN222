using System;
using System.Net.Http;
using System.Threading.Tasks;

static async Task GetDataAsync()
{
    HttpClient client = new HttpClient();
    string uri = "https://vnexpress.net/";

	try
	{
		HttpResponseMessage response = await client.GetAsync(uri);
		response.EnsureSuccessStatusCode();
		string responseBody = await response.Content.ReadAsStringAsync();
        Console.WriteLine(responseBody);
	}
	catch (HttpRequestException ex)
	{
        Console.WriteLine("Error: {0}", ex.Message);
	}
}

await GetDataAsync();