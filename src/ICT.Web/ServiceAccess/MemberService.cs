using System.Net;
using ICT.Model;

namespace ICT.Web.ServiceAccess;

public class MemberService
{
    private readonly HttpClient _client;

    public MemberService(IConfiguration configuration)
    {
        _client = new HttpClient { BaseAddress = new Uri(configuration["ApiUrl"]!) };
    }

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
            throw new InvalidOperationException("Kunne ikke få forbindelse til serveren.");
        }
    }
}
