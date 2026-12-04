using eCommerce.Application.Services;
using eCommerce.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace eCommerce.Mvc.UI.Areas.Categories.Controllers;

[Area("Categories")]
public class HomeController : Controller
{
    private const string CategoriesCacheKey = "CategoriesCache";

    private readonly CategoriesService _categoriesService;
    private readonly IMemoryCache _memoryCache;

    public HomeController(CategoriesService categoriesService, IMemoryCache memoryCache)
    {
        _categoriesService = categoriesService;
        _memoryCache = memoryCache;
    }

    public async Task<IActionResult> Index()
    {
        // Categories change rarely, so a short cache saves a query on every visit.
        var categories = await _memoryCache.GetOrCreateAsync(CategoriesCacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2);
            return await _categoriesService.GetAllCategoriesAsync();
        });

        return View(categories ?? new List<Category>());
    }
}
