using Microsoft.AspNetCore.Mvc;

namespace FirstMVCApp.Controllers
{
    public class CustomerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Details()
        {
            return Content("<h1>Customer Details</h1><p>This is the details page for a customer.</p>", "text/html");
        }

        public IActionResult File()
        {
            return File("~/css/site.css", "text/css");
        }


    }
}
