using Agriculture_Web.Lib;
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
        private readonly IS_CategoryService _categoryService;

        public ProductController(IS_ProductService productService, IS_CategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index(string? category, float? maxPrice, int page = 1, int pageSize = 9)
        {
            var allProducts = await _productService.GetAllCachedProductsAsync(24, 50);


            if (maxPrice.HasValue)
            {
                allProducts = allProducts
                    .Where(p => p.MaxPriceOut <= (float)maxPrice.Value)
                    .ToList();
            }

            if (!string.IsNullOrEmpty(category))
            {
                allProducts = allProducts
                    .Where(p => p.CategoryObj != null && p.CategoryObj.Name == category)
                    .ToList();
            }

            var pagedProducts = allProducts.ToPagedList(page, pageSize);

            var vm = new M_HomeViewModel
            {
                AllProducts = pagedProducts.ToList(),
                Menus = (await _categoryService.GetMenuAsync(GlobalVariables.supplierID)).data,
                MaxProductPrice = allProducts.Any() ? allProducts.Max(p => p.MaxPriceOut) + 50000f : 0f,
                SelectedCategory = category
            };

            ViewBag.PagedProducts = pagedProducts;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.Category = category;
            return View(vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var response = await _productService.GetDetailById(GlobalVariables.supplierID, id);
            Console.WriteLine($"API Response: {System.Text.Json.JsonSerializer.Serialize(response)}");
            if (response == null || response.data == null )
            {
                return NotFound("Không tìm thấy sản phẩm");
            }

            var product = response.data; 

            return View(product); 
        }

        public async Task<IActionResult> filterbyCategoryid(int categoryId,string? category, float? maxPrice, int page = 1, int pageSize = 9)
        {
             var allProducts = await _productService.GetAllCachedProductsAsync(categoryId,20);
            
            if (maxPrice.HasValue)
            {
                allProducts = allProducts
                    .Where(p => p.MaxPriceOut <= (float)maxPrice.Value)
                    .ToList();
            }

            if (!string.IsNullOrEmpty(category))
            {
                allProducts = allProducts
                    .Where(p => p.CategoryObj != null && p.CategoryObj.Name == category)
                    .ToList();
            }

            var pagedProducts = allProducts.ToPagedList(page, pageSize);

            var vm = new M_HomeViewModel
            {
                AllProducts = pagedProducts.ToList(),
                Menus = (await _categoryService.GetMenuAsync(GlobalVariables.supplierID)).data,
                MaxProductPrice = allProducts.Any() ? allProducts.Max(p => p.MaxPriceOut) + 50000f : 0f,
                SelectedCategory = category
            };

            ViewBag.PagedProducts = pagedProducts;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.Category = category;
            return View("Index",vm);
        }
    }
}