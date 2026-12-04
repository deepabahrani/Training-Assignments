using System.Globalization;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.Mvc.UI.Services;

/// <summary>View helpers: INR prices, star ratings and image paths.</summary>
public static class StoreFormat
{
    private static readonly CultureInfo Inr = CultureInfo.GetCultureInfo("en-IN");

    public static string Price(decimal value) => "₹" + value.ToString("N0", Inr);

    public static string PriceExact(decimal value) => "₹" + value.ToString("N2", Inr);

    public static string Stars(decimal rating)
    {
        var filled = (int)Math.Round(rating, MidpointRounding.AwayFromZero);
        filled = Math.Clamp(filled, 0, 5);
        return new string('★', filled) + new string('☆', 5 - filled);
    }

    /// <summary>Accepts a path under wwwroot or an absolute URL; falls back to a placeholder.</summary>
    public static string ImageUrl(this IUrlHelper url, string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return url.Content("~/Images/noimage.png");
        if (path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) return path;
        return url.Content("~/" + path.TrimStart('/'));
    }
}
