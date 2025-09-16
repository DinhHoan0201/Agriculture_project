using Microsoft.AspNetCore.Mvc;

namespace Agriculture_Web.Controllers;

public class NewsController : Controller
{
    
    public IActionResult Index()
    {
        return View();
    }
}