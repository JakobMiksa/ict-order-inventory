using System.Diagnostics;
using System.Security.Claims;
using ICT.Model;
using ICT.Web.Models;
using ICT.Web.ServiceAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ICT.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ProductService _productService;
    private readonly OrderService _orderService;

    public HomeController(IConfiguration configuration)
    {
        _productService = new ProductService(configuration);
        _orderService = new OrderService(configuration);
    }

    public async Task<IActionResult> Index()
    {
        List<Product> products = new List<Product>();
        ViewBag.Error = TempData["Error"];

        try
        {
            products = await _productService.GetAll();
        }
        catch (InvalidOperationException ex)
        {
            ViewBag.Error = ex.Message;
        }

        return View(products);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Order(List<int> productIds, List<int> quantities)
    {
        Order order = new Order();
        order.MemberId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        for (int i = 0; i < productIds.Count && i < quantities.Count; i++)
        {
            OrderLine line = new OrderLine();
            line.ProductId = productIds[i];
            line.Quantity = quantities[i];
            order.Lines.Add(line);
        }

        try
        {
            Order createdOrder = await _orderService.PlaceOrder(order);
            return View("Receipt", createdOrder);
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> MyOrders()
    {
        List<Order> orders = new List<Order>();
        int memberId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        ViewBag.Message = TempData["Message"];
        ViewBag.Error = TempData["Error"];

        try
        {
            orders = await _orderService.GetByMember(memberId);
        }
        catch (InvalidOperationException ex)
        {
            ViewBag.Error = ex.Message;
        }

        return View(orders);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int orderId)
    {
        int memberId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        try
        {
            await _orderService.Cancel(orderId, memberId);
            TempData["Message"] = "Ordre " + orderId + " er fortrudt, og varerne er lagt tilbage.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction("MyOrders");
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
