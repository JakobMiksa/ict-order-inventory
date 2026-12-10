using System.Net;
using System.Net.Http.Json;
using ICT.Model;

namespace ICT.Desktop.ServiceAccess;

public class MemberService
{
    private readonly HttpClient _client = new HttpClient { BaseAddress = new Uri(Program.ApiUrl) };

    public async Task<Member?> Login(Login login)
    {
        try
        {
            HttpResponseMessage response = await _client.PostAsJsonAsync("api/members/login", login);
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(await response.Content.ReadAsStringAsync());
            }

            return await response.Content.ReadFromJsonAsync<Member>();
        }
        catch (HttpRequestException)
        {
            throw new InvalidOperationException("Kan ikke få forbindelse til serveren.");
        }
    }
}
