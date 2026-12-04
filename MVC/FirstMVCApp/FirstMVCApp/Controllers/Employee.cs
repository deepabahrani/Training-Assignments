using FirstMVCApp.Views;
using Microsoft.AspNetCore.Mvc;

namespace FirstMVCApp.Controllers
{
    public class EmployeesController : Controller
    {
        // Stores the employee records
        public readonly Data<Employee> _employees;

        // Constructor: Initializes employee records
        public EmployeesController()
        {
            _employees = new Data<Employee>()
            {
                new Employee { EmployeeId = 1, EmployeeName = "John Doe", city = "New York" },
                new Employee { EmployeeId = 2, EmployeeName = "Jane Smith", city = "Los Angeles" },
                new Employee { EmployeeId = 3, EmployeeName = "Michael Johnson", city = "Chicago" }
            };
        }

        // Displays welcome message
        public IActionResult Index()
        {
            return Content(
                "<h1>Hello, Welcome to Bajaj Finserv!</h1>" +
                "<hr/>" +
                "<h6>Thank you for visiting our website.</h6>",
                "text/html"
            );
        }

        // Displays employee list
        public IActionResult List()
        {
            return Json(_employees);
        }

        // Returns CSS file
        public IActionResult Css()
        {
            return File("~/css/site.css", "text/css");
        }

        public IActionResult Office()
        {
            return View();
        }

        public IActionResult List2()
        {
            return View(_employees);
        }
    }
}
