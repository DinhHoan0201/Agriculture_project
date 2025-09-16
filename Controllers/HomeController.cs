using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Agriculture_Web.Models;

namespace Agriculture_Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        var products = new List<M_ProductModel>
        {
            new M_ProductModel { Name = "Apple", Price = 100 },
            new M_ProductModel { Name = "Banana", Price = 50 },
            new M_ProductModel { Name = "Apple", Price = 100 },
            new M_ProductModel { Name = "Banana", Price = 50 },
            new M_ProductModel { Name = "Carrot", Price = 30 },
            new M_ProductModel { Name = "Garlic", Price = 70 },
        };

        return View(products);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}