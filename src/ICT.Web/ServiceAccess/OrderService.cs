using ICT.Model;

namespace ICT.Web.ServiceAccess;

public class OrderService
{
    private readonly HttpClient _client;

    public OrderService(IConfiguration configuration)
    {
        _client = new HttpClient { BaseAddress = new Uri(configuration["ApiUrl"]!) };
    }

    public async Task<Order> PlaceOrder(Order order)
    {
        try
        {
            HttpResponseMessage response = await _client.PostAsJsonAsync("api/orders", order);
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(await response.Content.ReadAsStringAsync());
            }

            return (await response.Content.ReadFromJsonAsync<Order>())!;
        }
        catch (HttpRequestException)
        {
            throw new InvalidOperationException("Kunne ikke få forbindelse til serveren.");
        }
    }

    public async Task<List<Order>> GetByMember(int memberId)
    {
        try
        {
            HttpResponseMessage response = await _client.GetAsync("api/orders?memberId=" + memberId);
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Kunne ikke hente dine bestillinger.");
            }

            return (await response.Content.ReadFromJsonAsync<List<Order>>())!;
        }
        catch (HttpRequestException)
        {
            throw new InvalidOperationException("Kunne ikke få forbindelse til serveren.");
        }
    }

    public async Task Cancel(int orderId, int memberId)
    {
        try
        {
            HttpResponseMessage response = await _client.PostAsJsonAsync("api/orders/" + orderId + "/cancel", memberId);
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(await response.Content.ReadAsStringAsync());
            }
        }
        catch (HttpRequestException)
        {
            throw new InvalidOperationException("Kunne ikke få forbindelse til serveren.");
        }
    }
}
