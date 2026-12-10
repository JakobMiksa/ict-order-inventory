using ICT.BusinessLogic;
using ICT.Model;
using Microsoft.AspNetCore.Mvc;

namespace ICT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoundsController : ControllerBase
{
    private readonly OrderRoundLogic _orderRoundLogic;

    public RoundsController(IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("ICTOrderDb")!;
        _orderRoundLogic = new OrderRoundLogic(connectionString);
    }

    [HttpGet]
    public ActionResult<List<OrderRound>> GetAll()
    {
        return Ok(_orderRoundLogic.GetAll());
    }

    [HttpPost]
    public ActionResult<int> Create(OrderRound round)
    {
        try
        {
            int roundId = _orderRoundLogic.Create(round);
            return Ok(roundId);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id}/close")]
    public ActionResult Close(int id)
    {
        try
        {
            _orderRoundLogic.Close(id);
            return Ok();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
