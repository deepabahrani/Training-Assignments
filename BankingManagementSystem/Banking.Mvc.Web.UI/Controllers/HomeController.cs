using Microsoft.AspNetCore.Mvc;

namespace Banking.Mvc.Web.UI.Controllers;

public class HomeController : Controller
{
    // Keeps the starter project's conventional MVC home route available.
    [HttpGet]
    public IActionResult Index() => Content("Banking Management System is running. Use /customers, /accounts and /transactions routes.");
}
