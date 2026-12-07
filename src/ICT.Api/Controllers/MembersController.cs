using ICT.BusinessLogic;
using ICT.Model;
using Microsoft.AspNetCore.Mvc;

namespace ICT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly MemberLogic _memberLogic;

    public MembersController(IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("ICTOrderDb")!;
        _memberLogic = new MemberLogic(connectionString);
    }

    [HttpPost("login")]
    public ActionResult<Member> Login(Login login)
    {
        Member? member = _memberLogic.Login(login.Email, login.Password);
        if (member == null)
        {
            return Unauthorized("Forkert e-mail eller adgangskode.");
        }

        return Ok(member);
    }
}
