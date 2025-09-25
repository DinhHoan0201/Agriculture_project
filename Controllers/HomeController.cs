using System.Diagnostics;
using Agriculture_Web.Lib;
using Microsoft.AspNetCore.Mvc;
using Agriculture_Web.Models;
using Agriculture_Web.Services;
using X.PagedList.Extensions;
using System.Linq;

namespace Agriculture_Web.Controllers;

public class HomeController : Controller
{
    private readonly IS_ProductService  _productService;
    private readonly IS_CategoryService  _categoryService;
    private readonly IS_NewsService  _newsService;
    public HomeController(IS_ProductService productService , IS_CategoryService categoryService , IS_NewsService  newsService)
    {
        _productService = productService;
        _categoryService = categoryService;
        _newsService = newsService;
        
    }

    public async Task<IActionResult> Index(int page = 1, int pageSize = 6)
    {
        var colors = new List<string> { "bg-primary", "bg-success", "bg-warning", "bg-danger" };
        var introduce  = (await _newsService.GetAllIntroduceAsync(GlobalVariables.supplierID,1,20) ).data;
        for (int i = 0; i < introduce.Count; i++)
        {
            introduce[i].color = colors[i % colors.Count]; 
        }
        var vm = new M_HomeViewModel
        {
            Menus = (await _categoryService.GetMenuAsync(GlobalVariables.supplierID)).data ?? new List<M_CategoryModel>(),
            AllProducts = (await _productService.GetAllCachedProductsAsync(GlobalVariables.supplierID, 50)),
            New = (await _newsService.GetAllNewAsync(GlobalVariables.supplierID, 10)).data?? new List<M_NewItemsModel>(),
            Introduce = introduce,
        };
        
        return View(vm);
        
       
    }
    }


