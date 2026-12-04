namespace eCommerce.Application.Models;

public enum ProductSort
{
    Featured = 0,
    PriceLowHigh,
    PriceHighLow,
    TopRated,
    BiggestDiscount
}

/// <summary>Everything the shop page can filter, sort or page by. All members are optional.</summary>
public class ProductQuery
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public string? Gender { get; set; }
    public ProductSort Sort { get; set; } = ProductSort.Featured;

    /// <summary>Simple "first N" limit (used for related products). Ignored by paged searches.</summary>
    public int? Take { get; set; }

    /// <summary>1-based page number, used by SearchPagedAsync.</summary>
    public int Page { get; set; } = 1;
    public int? PageSize { get; set; }
}
