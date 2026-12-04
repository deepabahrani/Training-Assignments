using eCommerce.Application.Contracts;
using eCommerce.Application.Services;
using eCommerce.Domain;
using eCommerce.Mvc.UI.Filters;
using eCommerce.Mvc.UI.Models;
using eCommerce.Mvc.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace eCommerce.Mvc.UI.Controllers;

[Authorize]                       // must be logged in
[AutoValidateAntiforgeryToken]
public class CheckoutController : Controller
{
    private readonly CartBuilder _cartBuilder;
    private readonly OrdersService _orders;
    private readonly IPaymentGateway _gateway;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<CheckoutController> _logger;

    public CheckoutController(CartBuilder cartBuilder, OrdersService orders, IPaymentGateway gateway,
                              IWebHostEnvironment env, ILogger<CheckoutController> logger)
    {
        _cartBuilder = cartBuilder;
        _orders = orders;
        _gateway = gateway;
        _env = env;
        _logger = logger;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private string UserEmail => User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name ?? string.Empty;

    // STEP 1: delivery details
    [HttpGet]
   
    [RequireNonEmptyBag]
    public async Task<IActionResult> Index()
    {
        var cart = await _cartBuilder.BuildAsync(HttpContext.Session);
        if (!cart.Lines.Any()) return RedirectToAction("Index", "Cart");

        return View(new CheckoutViewModel
        {
            FullName = User.FindFirstValue("FullName") ?? string.Empty,
            Email = UserEmail,
            Cart = cart
        });
    }

    // STEP 2: save the order as "Pending" and create the Razorpay order
    [HttpPost]
    
    [RequireNonEmptyBag] 
    [EnableRateLimiting("checkout")]
    public async Task<IActionResult> Place(CheckoutViewModel model)
    {
        var cart = await _cartBuilder.BuildAsync(HttpContext.Session);
        if (!cart.Lines.Any()) return RedirectToAction("Index", "Cart");

        model.Cart = cart;
        model.Email = UserEmail;
        if (!ModelState.IsValid) return View("Index", model);

        var order = new Order
        {
            UserId = UserId,
            OrderDate = DateTime.Now,
            FullName = model.FullName.Trim(),
            Email = UserEmail,
            Phone = model.Phone.Trim(),
            Address = model.Address.Trim(),
            City = model.City.Trim(),
            PostalCode = model.PostalCode.Trim(),
            Subtotal = cart.Lines.Sum(l => l.Product.UnitPrice * l.Quantity),
            Discount = cart.Savings,
            Total = cart.Subtotal,
            Status = OrderStatus.Pending,
            Items = cart.Lines.Select(l => new OrderItem
            {
                ProductId = l.Product.ProductId,
                ProductName = l.Product.ProductName,
                UnitPrice = l.Product.UnitPrice,
                DiscountPercent = l.Product.Discount,
                Price = l.Product.DiscountedPrice,
                Quantity = l.Quantity
            }).ToList()
        };

        await _orders.CreateOrderAsync(order);

        if (_gateway.IsConfigured)
        {
            try
            {
                var gatewayOrderId = await _gateway.CreateOrderAsync(order.Total, $"order_{order.OrderId}");
                await _orders.SetGatewayOrderIdAsync(order.OrderId, gatewayOrderId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not create the Razorpay order for order {OrderId}", order.OrderId);
                await _orders.MarkFailedAsync(order.OrderId);
                ModelState.AddModelError(string.Empty, "We could not start the payment. Please try again in a moment.");
                return View("Index", model);
            }
        }

        return RedirectToAction(nameof(Pay), new { id = order.OrderId });
    }

    // STEP 3: payment page (opens the Razorpay popup)
    [HttpGet]
    public async Task<IActionResult> Pay(int id)
    {
        var order = await _orders.GetForUserAsync(id, UserId);
        if (order is null) return NotFound();
        if (order.Status == OrderStatus.Paid) return RedirectToAction("Invoice", "Orders", new { id });
        if (order.Status != OrderStatus.Pending) return RedirectToAction("Index", "Orders");

        var model = new PayViewModel { Order = order, AmountInPaise = (long)Math.Round(order.Total * 100m) };

        if (!_gateway.IsConfigured)
        {
            model.IsDemoMode = _env.IsDevelopment();
            model.Unavailable = !_env.IsDevelopment();
            return View(model);
        }

        // Create the Razorpay order now if it is missing (for example keys were added later).
        if (string.IsNullOrEmpty(order.RazorpayOrderId))
        {
            try
            {
                var gatewayOrderId = await _gateway.CreateOrderAsync(order.Total, $"order_{order.OrderId}");
                await _orders.SetGatewayOrderIdAsync(order.OrderId, gatewayOrderId);
                order.RazorpayOrderId = gatewayOrderId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not create the Razorpay order for order {OrderId}", order.OrderId);
                model.Unavailable = true;
                return View(model);
            }
        }

        model.KeyId = _gateway.KeyId;
        return View(model);
    }

    // STEP 4: Razorpay calls back (via the browser) - VERIFY the signature on the server
    [HttpPost]
    public async Task<IActionResult> Verify(string razorpay_order_id, string razorpay_payment_id, string razorpay_signature)
    {
        var order = await _orders.GetByGatewayOrderIdAsync(razorpay_order_id, UserId);
        if (order is null) return NotFound();

        if (order.Status == OrderStatus.Paid)
            return RedirectToAction("Invoice", "Orders", new { id = order.OrderId });

        if (!_gateway.VerifySignature(razorpay_order_id, razorpay_payment_id, razorpay_signature))
        {
            _logger.LogWarning("Invalid Razorpay signature for order {OrderId}", order.OrderId);
            await _orders.MarkFailedAsync(order.OrderId);
            TempData["PayError"] = "We could not verify your payment. If money was deducted it will be refunded; please contact support with your order number.";
            return RedirectToAction("Index", "Orders");
        }

        await _orders.MarkPaidAsync(order.OrderId, razorpay_payment_id);
        HttpContext.Session.SaveCart(new Dictionary<int, int>());   // empty the bag

        return RedirectToAction("Invoice", "Orders", new { id = order.OrderId, success = true });
    }

    // Demo only: lets you test the invoice + PDF flow before you have Razorpay keys.
    [HttpPost]
    public async Task<IActionResult> SimulatePay(int id)
    {
        if (!_env.IsDevelopment() || _gateway.IsConfigured) return NotFound();

        var order = await _orders.GetForUserAsync(id, UserId);
        if (order is null) return NotFound();

        await _orders.MarkPaidAsync(order.OrderId, "demo_" + Guid.NewGuid().ToString("N")[..14]);
        HttpContext.Session.SaveCart(new Dictionary<int, int>());

        return RedirectToAction("Invoice", "Orders", new { id = order.OrderId, success = true });
    }
}
