using System;
using System.Net.Http;
using System.Net.Http.Headers;

public class ApiBaseTest
{
    protected readonly HttpClient client;

    public ApiBaseTest()
    {
        client = new HttpClient
        {
            BaseAddress = new Uri("https://reqres.in/")
        };

        client.DefaultRequestHeaders.Accept.Clear();
        client.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

        client.DefaultRequestHeaders.Add("x-api-key", "reqres_7ac780889cbe494ca1c90cfa85fe786a");
    }

    protected async Task<(HttpResponseMessage, string)> GetAsync(string url)
    {
        var response = await client.GetAsync(url);
        var content = await response.Content.ReadAsStringAsync();
        return (response, content);
    }
}