using eCommerce.Mvc.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace eCommerce.Mvc.UI.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RequireNonEmptyBagAttribute : ActionFilterAttribute
{
    // Runs BEFORE the action method
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.HttpContext.Session.CartCount() == 0)
        {
            // Setting Result short-circuits: the action never runs.
            context.Result = new RedirectToActionResult("Index", "Cart", new { area = "" });
        }
    }
}