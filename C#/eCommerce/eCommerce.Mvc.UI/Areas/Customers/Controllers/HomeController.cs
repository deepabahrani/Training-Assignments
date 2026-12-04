using Microsoft.AspNetCore.Mvc;
using eCommerce.Application.Services;

namespace eCommerce.Mvc.UI.Areas.Customers.Controllers;

[Area("Customers")]

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
    private readonly ProductsService _productService;
    
    public HomeController(ProductsService productService)
    {
        _productService = productService;
    }
    public async Task<IActionResult> ProductDetails(int productId)
    {
        var product = await _productService.GetProductDetails(productId);
       
        return View(product);
    }
}
