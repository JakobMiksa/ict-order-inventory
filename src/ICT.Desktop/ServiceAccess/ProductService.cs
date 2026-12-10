using System.Net.Http.Json;
using ICT.Model;

namespace ICT.Desktop.ServiceAccess;

public class ProductService
{
    private readonly HttpClient _client = new HttpClient { BaseAddress = new Uri(Program.ApiUrl) };

    public async Task<List<Product>> GetAll()
    {
        try
        {
            return (await _client.GetFromJsonAsync<List<Product>>("api/products"))!;
        }
        catch (HttpRequestException)
        {
            throw new InvalidOperationException("Kan ikke få forbindelse til serveren.");
        }
    }

    public async Task Create(Product product)
    {
        try
        {
            HttpResponseMessage response = await _client.PostAsJsonAsync("api/products", product);
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(await response.Content.ReadAsStringAsync());
            }
        }
        catch (HttpRequestException)
        {
            throw new InvalidOperationException("Kan ikke få forbindelse til serveren.");
        }
    }

    public async Task Update(Product product)
    {
        try
        {
            HttpResponseMessage response = await _client.PutAsJsonAsync($"api/products/{product.Id}", product);
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(await response.Content.ReadAsStringAsync());
            }
        }
        catch (HttpRequestException)
        {
            throw new InvalidOperationException("Kan ikke få forbindelse til serveren.");
        }
    }

    public async Task AddStock(int productId, int amount)
    {
        try
        {
            HttpResponseMessage response = await _client.PostAsJsonAsync($"api/products/{productId}/stock", amount);
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(await response.Content.ReadAsStringAsync());
            }
        }
        catch (HttpRequestException)
        {
            throw new InvalidOperationException("Kan ikke få forbindelse til serveren.");
        }
    }
}
