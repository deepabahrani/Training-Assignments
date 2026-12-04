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
            Featured = await _productsService.GetFeaturedAsync(8)
        };
        return View(model);
    }
    public IActionResult HttpStatus(int code) => View(code);

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
