using Microsoft.AspNetCore.Mvc;

namespace Agriculture_Web.Controllers;

public class ProductController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}