using Agriculture_Web.Lib;
using Agriculture_Web.Models;
using Agriculture_Web.Services;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
namespace Agriculture_Web.Controllers;

public class NewsController : Controller
{
    private readonly IS_CategoryService _categoryService;
    private readonly IS_NewsService _newsService;

    public NewsController(IS_CategoryService categoryService , IS_NewsService newsService)
    {
        _categoryService = categoryService;
        _newsService = newsService;
    }
    public async Task<IActionResult> Index()
    {
        var newsResponse = await _newsService.GetAllNewAsync(GlobalVariables.supplierID, 10);
        var newsList = newsResponse.data ?? new List<M_NewItemsModel>();
        var vm = new M_HomeViewModel
        {
            LatestNews = newsList.OrderByDescending(n => n.timer).FirstOrDefault(),
            New = (await _newsService.GetAllNewAsync(GlobalVariables.supplierID, 10)).data?? new List<M_NewItemsModel>()
        };
        return View(vm);
    }

    public async Task<IActionResult> showbyID(int id)
    {
        var news = await _newsService.GetById(id);
        var vm = new M_HomeViewModel
        {
            New = (await _newsService.GetAllNewAsync(GlobalVariables.supplierID, 10)).data ?? new List<M_NewItemsModel>(),
            LatestNews = news.data ,
        };
        return View("Index",vm);
        
    }
}