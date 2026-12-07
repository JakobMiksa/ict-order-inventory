using System.Security.Claims;
using ICT.Model;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace ICT.Web.Controllers;

public class AccountController : Controller
{
    private readonly string _apiUrl;

    public AccountController(IConfiguration configuration)
    {
        _apiUrl = configuration["ApiUrl"]!;
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password)
    {
        Login login = new Login();
        login.Email = email ?? "";
        login.Password = password ?? "";

        try
        {
            HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.PostAsJsonAsync(_apiUrl + "api/members/login", login);

            if (response.IsSuccessStatusCode)
            {
                Member member = (await response.Content.ReadFromJsonAsync<Member>())!;

                List<Claim> claims = new List<Claim>();
                claims.Add(new Claim(ClaimTypes.NameIdentifier, member.Id.ToString()));
                claims.Add(new Claim(ClaimTypes.Name, member.Name));
                ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = await response.Content.ReadAsStringAsync();
        }
        catch (HttpRequestException)
        {
            ViewBag.Error = "Kunne ikke få forbindelse til serveren.";
        }

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }
}
