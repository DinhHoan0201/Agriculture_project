using Agriculture_Web.Models;
using Agriculture_Web.Services;
using Microsoft.AspNetCore.Mvc;
using X.PagedList;
using X.PagedList.Extensions;

namespace Agriculture_Web.Controllers
{
    public class ProductController : Controller
    {
        private readonly IS_ProductService _productService;

        public ProductController(IS_ProductService productService)
        {
            _productService = productService;
        }
        
    

        public async Task<IActionResult> Index(int page = 1, int pageSize = 9)
        {
            var allProducts = await _productService.GetAllCachedProductsAsync(0, 50);

            var pagedProducts = allProducts.ToPagedList(page, pageSize);

            return View(pagedProducts); 
        }

        
        public async Task<IActionResult> ApiPaging(int page = 1, int pageSize = 9, int supplierId = 0)
        {
            var response = await _productService.GetProductsAsync(supplierId, page, pageSize);

            if (response.result == 1 && response.data != null)
            {
                return View("Index", response.data);
            }

            return View("Index", new List<M_ProductModel>());
        }
    }
}