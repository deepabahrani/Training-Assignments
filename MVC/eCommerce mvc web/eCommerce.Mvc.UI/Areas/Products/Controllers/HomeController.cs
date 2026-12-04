using eCommerce.Application.Contracts;
using eCommerce.Application.Services;
using eCommerce.Mvc.UI.Models;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.Mvc.UI.Areas.Products.Controllers;

[Area("Products")]
public class HomeController : Controller
{
    private readonly ProductsService _productsService;
    private readonly CategoriesService _categoriesService;

    public HomeController(ProductsService productsService, CategoriesService categoriesService)
    {
        _productsService = productsService;
        _categoriesService = categoriesService;
    }

    public async Task<IActionResult> Index(string? q, int? categoryId, string? gender, string? sort)
    {
        var model = new ProductListViewModel
        {
            Query = q,
            CategoryId = categoryId,
            Gender = gender,
            Sort = sort,
            Categories = await _categoriesService.GetAllCategoriesAsync(),
            Products = await _productsService.SearchAsync(new ProductQuery(q, categoryId, gender, sort))
        };
        return View(model);
    }

    // Kept for old links: /Products/Home/CategoryWiseProducts/3
    public IActionResult CategoryWiseProducts(int id) =>
        RedirectToAction(nameof(Index), new { categoryId = id });

    public async Task<IActionResult> Details(int id)
    {
        var product = await _productsService.GetProductDetails(id);
        if (product is null) return NotFound();

        return View(new ProductDetailsViewModel
        {
            Product = product,
            Related = await _productsService.GetRelatedAsync(product.CategoryId, product.ProductId, 4)
        });
    }
}
