using System.Net.Http.Json;
using ICT.Model;

string apiUrl = "http://localhost:5003/";
int productId = 4;
int customers = 10;
int addedStock = 0;
if (args.Length > 0)
{
    addedStock = int.Parse(args[0]);
}

HttpClient client = new HttpClient();

List<Product> productsBefore = (await client.GetFromJsonAsync<List<Product>>(apiUrl + "api/products"))!;
int stockBefore = productsBefore.First(p => p.Id == productId).StockQuantity;

List<Task<HttpResponseMessage>> orderCalls = new List<Task<HttpResponseMessage>>();
for (int i = 0; i < customers; i++)
{
    Order order = new Order();
    order.MemberId = 1;
    order.Lines.Add(new OrderLine { ProductId = productId, Quantity = 1 });
    orderCalls.Add(client.PostAsJsonAsync(apiUrl + "api/orders", order));
}

List<Task> allCalls = new List<Task>(orderCalls);
if (addedStock > 0)
{
    allCalls.Add(client.PostAsJsonAsync(apiUrl + $"api/products/{productId}/stock", addedStock));
}

await Task.WhenAll(allCalls);

int succeeded = orderCalls.Count(call => call.Result.IsSuccessStatusCode);
Console.WriteLine($"{customers} kunder bestiller vare {productId} på samme tid. Der var {stockBefore} på lager.");
if (addedStock > 0)
{
    Console.WriteLine($"Imens lægger administratoren {addedStock} på lager.");
}
Console.WriteLine($"{succeeded} bestillinger lykkedes, {customers - succeeded} blev afvist.");

List<Product> productsAfter = (await client.GetFromJsonAsync<List<Product>>(apiUrl + "api/products"))!;
Product product = productsAfter.First(p => p.Id == productId);
Console.WriteLine($"{product.Name} har nu {product.StockQuantity} på lager. Det skal være {stockBefore} + {addedStock} - {succeeded} = {stockBefore + addedStock - succeeded}.");
