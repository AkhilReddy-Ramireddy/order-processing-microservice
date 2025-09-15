using System.Net.Http.Json;
using System.Text.Json;
var client = new HttpClient();
for (int i = 1; i <= 10; i++)
{
    var order = new {
        CustomerName = $"Customer {i}",
        Item = $"Item-{i}",
        Amount = 10.0m * i
    };
    var resp = await client.PostAsJsonAsync("http://localhost:5000/api/orders", order);
    Console.WriteLine($"Posted order {i}: {resp.StatusCode}");
}
