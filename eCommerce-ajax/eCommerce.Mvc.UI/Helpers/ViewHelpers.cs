using System.Globalization;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.Mvc.UI.Helpers;

public static class ViewHelpers
{
    private static readonly CultureInfo India = CultureInfo.GetCultureInfo("en-IN");

    /// <summary>1,499 -> "₹1,499" (Indian digit grouping). Pass showPaise for "₹1,499.50".</summary>
    public static string Inr(this decimal amount, bool showPaise = false) =>
        "₹" + amount.ToString(showPaise ? "N2" : "N0", India);

    public static string RatingText(this decimal rating) =>
        rating.ToString("0.0", CultureInfo.InvariantCulture);

    /// <summary>
    /// Turns whatever is stored in a Picture column into a usable src:
    /// empty -> placeholder, absolute http(s) URL -> unchanged, anything else -> path under wwwroot.
    /// </summary>
    public static string ImageUrl(this IUrlHelper url, string? picture)
    {
        if (string.IsNullOrWhiteSpace(picture))
            return url.Content("~/Images/noimage.png");

        var path = picture.Trim();

        if (Uri.TryCreate(path, UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            return path;

        return url.Content("~/" + path.TrimStart('~', '/', '\\'));
    }

    public static string SortLabel(this eCommerce.Application.Models.ProductSort sort) => sort switch
    {
        eCommerce.Application.Models.ProductSort.PriceLowHigh => "Price: low to high",
        eCommerce.Application.Models.ProductSort.PriceHighLow => "Price: high to low",
        eCommerce.Application.Models.ProductSort.TopRated => "Top rated",
        eCommerce.Application.Models.ProductSort.BiggestDiscount => "Biggest discount",
        _ => "Featured"
    };
}
