using System.ComponentModel.DataAnnotations;
using eCommerce.Domain;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace eCommerce.Mvc.UI.Models;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Please enter your full name."), StringLength(100)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    // Display only - the email always comes from the logged-in account.
    public string? Email { get; set; }

    [Required(ErrorMessage = "Please enter your mobile number.")]
    [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter a valid 10-digit mobile number.")]
    [Display(Name = "Mobile number")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your address."), StringLength(250)]
    [Display(Name = "Delivery address")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your city."), StringLength(80)]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your PIN code.")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "Enter a valid 6-digit PIN code.")]
    [Display(Name = "PIN code")]
    public string PostalCode { get; set; } = string.Empty;

    // Rebuilt on the server every time - never taken from the browser.
    [BindNever, ValidateNever]
    public CartViewModel Cart { get; set; } = new();
}

public class PayViewModel
{
    public Order Order { get; set; } = null!;
    public string KeyId { get; set; } = string.Empty;
    public long AmountInPaise { get; set; }

    /// <summary>No Razorpay keys configured: show the demo button (Development only).</summary>
    public bool IsDemoMode { get; set; }

    /// <summary>No keys and not Development: payments cannot be taken.</summary>
    public bool Unavailable { get; set; }
}
