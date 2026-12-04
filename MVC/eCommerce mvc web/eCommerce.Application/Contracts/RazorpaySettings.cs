namespace eCommerce.Application.Contracts;

/// <summary>Bound from the "Razorpay" section of appsettings. The secret never leaves the server.</summary>
public class RazorpaySettings
{
    public string KeyId { get; set; } = string.Empty;
    public string KeySecret { get; set; } = string.Empty;
}
