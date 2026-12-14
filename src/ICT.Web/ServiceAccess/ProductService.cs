using ICT.Model;

namespace ICT.Web.ServiceAccess;

public class ProductService
{
    private readonly HttpClient _client;

    public ProductService(IConfiguration configuration)
    {
        _client = new HttpClient { BaseAddress = new Uri(configuration["ApiUrl"]!) };
    }

    public async Task<List<Product>> GetAll()
    {
        try
        {
            HttpResponseMessage response = await _client.GetAsync("api/products");
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Kunne ikke hente varerne.");
            }

            return (await response.Content.ReadFromJsonAsync<List<Product>>())!;
        }
        catch (HttpRequestException)
        {
            throw new InvalidOperationException("Kunne ikke få forbindelse til serveren.");
        }
    }
}
