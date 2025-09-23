using Agriculture_Web.Lib;
using Agriculture_Web.Models;
using Agriculture_Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Agriculture_Web.Controllers;

public class CategoryController: Controller
{
    private readonly IS_CategoryService _categoryService;

    public CategoryController(IS_CategoryService categoryService)
    {
        _categoryService = categoryService;
    }
    public async Task<IActionResult> Category()
    {
        var data = await _categoryService.GetMenuAsync(GlobalVariables.supplierID);

       return View(data);
    }

    
}