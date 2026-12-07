using ICT.BusinessLogic;
using ICT.Model;
using Microsoft.AspNetCore.Mvc;

namespace ICT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductLogic _productLogic;

    public ProductsController(IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("ICTOrderDb")!;
        _productLogic = new ProductLogic(connectionString);
    }

    [HttpGet]
    public ActionResult<List<Product>> GetAll()
    {
        return Ok(_productLogic.GetAll());
    }

    [HttpPost]
    public ActionResult<int> Create(Product product)
    {
        try
        {
            int productId = _productLogic.Create(product);
            return Ok(productId);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public ActionResult Update(int id, Product product)
    {
        try
        {
            product.Id = id;
            _productLogic.Update(product);
            return Ok();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id}/stock")]
    public ActionResult AddStock(int id, [FromBody] int amount)
    {
        try
        {
            _productLogic.AddStock(id, amount);
            return Ok();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
