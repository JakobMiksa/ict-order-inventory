using System.Net.Http.Json;
using ICT.Model;

namespace ICT.Desktop.ServiceAccess;

public class RoundService
{
    private readonly HttpClient _client = new HttpClient { BaseAddress = new Uri(Program.ApiUrl) };

    public async Task<List<OrderRound>> GetAll()
    {
        try
        {
            return (await _client.GetFromJsonAsync<List<OrderRound>>("api/rounds"))!;
        }
        catch (HttpRequestException)
        {
            throw new InvalidOperationException("Kan ikke få forbindelse til serveren.");
        }
    }

    public async Task Create(OrderRound round)
    {
        try
        {
            HttpResponseMessage response = await _client.PostAsJsonAsync("api/rounds", round);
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

    public async Task Close(int id)
    {
        try
        {
            HttpResponseMessage response = await _client.PostAsync($"api/rounds/{id}/close", null);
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
