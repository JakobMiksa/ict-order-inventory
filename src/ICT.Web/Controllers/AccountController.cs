using System.Security.Claims;
using ICT.Model;
using ICT.Web.ServiceAccess;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace ICT.Web.Controllers;

public class AccountController : Controller
{
    private readonly MemberService _memberService;

    public AccountController(IConfiguration configuration)
    {
        _memberService = new MemberService(configuration);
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
            Member? member = await _memberService.Login(login);
            if (member == null)
            {
                ViewBag.Error = "Forkert e-mail eller adgangskode.";
                return View();
            }

            List<Claim> claims = new List<Claim>();
            claims.Add(new Claim(ClaimTypes.NameIdentifier, member.Id.ToString()));
            claims.Add(new Claim(ClaimTypes.Name, member.Name));
            ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
            return RedirectToAction("Index", "Home");
        }
        catch (InvalidOperationException ex)
        {
            ViewBag.Error = ex.Message;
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
