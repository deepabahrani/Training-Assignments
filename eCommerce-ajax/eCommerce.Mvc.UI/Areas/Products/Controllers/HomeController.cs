using eCommerce.Application.Models;
using eCommerce.Application.Services;
using eCommerce.Mvc.UI.Models;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.Mvc.UI.Areas.Products.Controllers;

[Area("Products")]
public class HomeController : Controller
{
    private const int PageSize = 12;

    private readonly ProductsService _productsService;
    private readonly CategoriesService _categoriesService;

    public HomeController(ProductsService productsService, CategoriesService categoriesService)
    {
        _productsService = productsService;
        _categoriesService = categoriesService;
    }

    // Full page.  GET /Products?q=boot&categoryId=1&gender=Men&sort=TopRated&page=2
    // Works without JavaScript; the AJAX scripts then take over from here.
    public async Task<IActionResult> Index(string? q, int? categoryId, string? gender,
        ProductSort sort = ProductSort.Featured, int page = 1)
    {
        return View(await BuildModelAsync(q, categoryId, gender, sort, page));
    }

    // Only the results (grid + pager). GET /Products/Home/List?... - called by the AJAX scripts.
    // A separate URL from Index on purpose: the browser can never mix up a fragment with a full page
    // (for example when the Back button reuses a cached response).
    [HttpGet]
    public async Task<IActionResult> List(string? q, int? categoryId, string? gender,
        ProductSort sort = ProductSort.Featured, int page = 1)
    {
        var model = await BuildModelAsync(q, categoryId, gender, sort, page);
        Response.Headers.CacheControl = "no-store";
        return PartialView("_ProductList", model);
    }

    // Old links (/Products/Home/CategoryWiseProducts/3) keep working.
    public IActionResult CategoryWiseProducts(int id) =>
        RedirectToAction(nameof(Index), new { categoryId = id });

    public async Task<IActionResult> Details(int id)
    {
        var product = await _productsService.GetProductDetails(id);
        if (product is null)
            return NotFound();

        return View(new ProductDetailsViewModel
        {
            Product = product,
            Related = await _productsService.GetRelatedProductsAsync(product)
        });
    }

    private async Task<ProductListViewModel> BuildModelAsync(string? q, int? categoryId, string? gender,
        ProductSort sort, int page)
    {
        var result = await _productsService.SearchProductsPagedAsync(new ProductQuery
        {
            Search = q,
            CategoryId = categoryId,
            Gender = gender,
            Sort = sort,
            Page = page,
            PageSize = PageSize
        });

        return new ProductListViewModel
        {
            Search = q?.Trim(),
            CategoryId = categoryId,
            Gender = gender,
            Sort = sort,
            Categories = await _categoriesService.GetAllCategoriesAsync(),
            Products = result.Items,
            Page = result.Page,          // the repository clamps out-of-range pages
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }
}
