using Agriculture_Web.Lib;
using Agriculture_Web.Models;
using Agriculture_Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Agriculture_Web.Controllers;

public class ContactController : Controller
{
    private readonly IS_ContactService _contactService;
    public ContactController (IS_ContactService contactService)
    {
        _contactService = contactService;
    }
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] M_ContactModel model)
    {
        var response = await _contactService.PostContact(
            model.supplierId,
            model.name, 
            model.email,
            model.phone,
            model.title,
            model.detail,
            model.createdAt
        );
        return Json(response);
    }
}