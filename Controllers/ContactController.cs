using Microsoft.AspNetCore.Mvc;

namespace Agriculture_Web.Controllers;

public class ContactController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}