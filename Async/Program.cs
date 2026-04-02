using System;
using System.Net.Http;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        HttpClient client = new HttpClient();

        string data = await client.GetStringAsync("https://jsonplaceholder.typicode.com/posts");

        // Console.WriteLine(data);

        Task t1 = Task.Delay(2000);
        Task t2 = Task.Delay(3000);

        await Task.WhenAll(t1, t2);

        Console.WriteLine("Done");
    }
}