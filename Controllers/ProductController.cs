using Agriculture_Web.Models;
using Microsoft.AspNetCore.Mvc;
using X.PagedList;
using X.PagedList.Extensions;
namespace Agriculture_Web.Controllers;
public class ProductController : Controller
{
    // GET
    public IActionResult Index(int? page)
    {
        var products = new List<M_ProductModel>
        {
            new M_ProductModel { Name = "Apple", Price = 100 },
            new M_ProductModel { Name = "Banana", Price = 50 },
            new M_ProductModel { Name = "Carrot", Price = 30 },
            new M_ProductModel { Name = "Garlic", Price = 70 },
            new M_ProductModel { Name = "Grapes", Price = 120 },
            new M_ProductModel { Name = "Lecture", Price = 200 },
            new M_ProductModel { Name = "Onion", Price = 80 },
            new M_ProductModel { Name = "Potato", Price = 20 },
            new M_ProductModel { Name = "Tomato", Price = 40 },
            new M_ProductModel { Name = "Mango", Price = 90 },
            new M_ProductModel { Name = "Orange", Price = 60 },
            new M_ProductModel { Name = "Lemon", Price = 35 },
        };
        int pageSize = 9;
        int pageNumber = page?? 1;
        var pageProducts = products.ToPagedList(pageNumber, pageSize);
        return View(pageProducts);

    }
}