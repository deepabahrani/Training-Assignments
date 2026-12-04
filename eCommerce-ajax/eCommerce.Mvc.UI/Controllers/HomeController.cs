using System.Diagnostics;
using eCommerce.Application.Services;
using eCommerce.Mvc.UI.Models;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.Mvc.UI.Controllers;

public class HomeController : Controller
{
    private readonly ProductsService _productsService;
    private readonly CategoriesService _categoriesService;

    public HomeController(ProductsService productsService, CategoriesService categoriesService)
    {
        _productsService = productsService;
        _categoriesService = categoriesService;
    }

    public async Task<IActionResult> Index()
    {
        var model = new StoreHomeViewModel
        {
            Categories = await _categoriesService.GetAllCategoriesAsync(),
            Products = await _productsService.GetFeaturedProductsAsync(8)
        };

        return View(model);
    }

    public IActionResult Privacy() => View();

    /// <summary>Target of UseStatusCodePagesWithReExecute: 404 gets its own page, the rest the generic one.</summary>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult HttpStatus(int code)
    {
        if (code == 404)
            return View("NotFound");

        return View("Error", new ErrorViewModel { RequestId = RequestId() });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = RequestId() });

    private string RequestId() => Activity.Current?.Id ?? HttpContext.TraceIdentifier;
}
