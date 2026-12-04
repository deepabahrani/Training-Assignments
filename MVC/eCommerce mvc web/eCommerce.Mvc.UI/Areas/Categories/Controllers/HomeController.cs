using eCommerce.Application.Services;
using eCommerce.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace eCommerce.Mvc.UI.Areas.Categories.Controllers;

[Area("Categories")]
public class HomeController : Controller
{
    private const string CacheKey = "CategoriesCache";
    private readonly CategoriesService _categoriesService;
    private readonly IMemoryCache _memoryCache;

    public HomeController(CategoriesService categoriesService, IMemoryCache memoryCache)
    {
        _categoriesService = categoriesService;
        _memoryCache = memoryCache;
    }

    public async Task<IActionResult> Index()
    {
        if (!_memoryCache.TryGetValue(CacheKey, out List<Category>? categories) || categories is null)
        {
            categories = await _categoriesService.GetAllCategoriesAsync();
            _memoryCache.Set(CacheKey, categories, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2)
            });
        }

        return View(categories);
    }
}
