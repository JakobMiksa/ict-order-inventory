using System.Diagnostics;
using System.Security.Claims;
using ICT.Model;
using ICT.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ICT.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly string _apiUrl;

    public HomeController(IConfiguration configuration)
    {
        _apiUrl = configuration["ApiUrl"]!;
    }

    public async Task<IActionResult> Index()
    {
        List<Product> products = new List<Product>();
        ViewBag.Error = TempData["Error"];

        try
        {
            HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync(_apiUrl + "api/products");

            if (response.IsSuccessStatusCode)
            {
                products = (await response.Content.ReadFromJsonAsync<List<Product>>())!;
            }
            else
            {
                ViewBag.Error = "Kunne ikke hente varerne.";
            }
        }
        catch (HttpRequestException)
        {
            ViewBag.Error = "Kunne ikke få forbindelse til serveren.";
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
            HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.PostAsJsonAsync(_apiUrl + "api/orders", order);

            if (response.IsSuccessStatusCode)
            {
                Order createdOrder = (await response.Content.ReadFromJsonAsync<Order>())!;
                return View("Receipt", createdOrder);
            }

            TempData["Error"] = await response.Content.ReadAsStringAsync();
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Kunne ikke få forbindelse til serveren.";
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
            HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync(_apiUrl + "api/orders?memberId=" + memberId);

            if (response.IsSuccessStatusCode)
            {
                orders = (await response.Content.ReadFromJsonAsync<List<Order>>())!;
            }
            else
            {
                ViewBag.Error = "Kunne ikke hente dine bestillinger.";
            }
        }
        catch (HttpRequestException)
        {
            ViewBag.Error = "Kunne ikke få forbindelse til serveren.";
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
            HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.PostAsJsonAsync(_apiUrl + "api/orders/" + orderId + "/cancel", memberId);

            if (response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Ordre " + orderId + " er fortrudt, og varerne er lagt tilbage.";
            }
            else
            {
                TempData["Error"] = await response.Content.ReadAsStringAsync();
            }
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Kunne ikke få forbindelse til serveren.";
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
