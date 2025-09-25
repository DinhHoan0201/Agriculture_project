using Microsoft.AspNetCore.Mvc;

namespace Agriculture_Web.Controllers;

public class NewsDetailController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}