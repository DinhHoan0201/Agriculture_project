using Agriculture_Web.Models;
using Agriculture_Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Agriculture_Web.Controllers;

public class NewsController : Controller
{
    private readonly IS_CategoryService _categoryService;

    public NewsController(IS_CategoryService categoryService)
    {
        _categoryService = categoryService;
    }
    public async Task<IActionResult> Index()
    {
        var vm = new M_HomeViewModel
        {
            Menus = (await _categoryService.GetMenuAsync(24)).data ?? new List<M_CategoryModel>()
        };

        return View(vm);
    }
}