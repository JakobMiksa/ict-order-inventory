using ICT.BusinessLogic;
using ICT.Model;
using Microsoft.AspNetCore.Mvc;

namespace ICT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderLogic _orderLogic;

    public OrdersController(IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("ICTOrderDb")!;
        _orderLogic = new OrderLogic(connectionString);
    }

    [HttpGet]
    public ActionResult<List<Order>> GetForMember(int memberId)
    {
        return Ok(_orderLogic.GetForMember(memberId));
    }

    [HttpPost]
    public ActionResult<Order> Create(Order order)
    {
        try
        {
            _orderLogic.PlaceOrder(order);
            return Ok(order);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id}/cancel")]
    public ActionResult Cancel(int id, [FromBody] int memberId)
    {
        try
        {
            _orderLogic.Cancel(id, memberId);
            return Ok();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
