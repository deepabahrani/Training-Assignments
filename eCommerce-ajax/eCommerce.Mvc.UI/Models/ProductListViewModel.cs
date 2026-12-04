using eCommerce.Application.Models;
using eCommerce.Domain;

namespace eCommerce.Mvc.UI.Models;

public class ProductListViewModel
{
    public List<Product> Products { get; set; } = new();
    public List<Category> Categories { get; set; } = new();

    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public string? Gender { get; set; }
    public ProductSort Sort { get; set; } = ProductSort.Featured;

    // Paging (filled from PagedResult)
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
    public int TotalCount { get; set; }
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));
    public int FirstItem => TotalCount == 0 ? 0 : (Page - 1) * PageSize + 1;
    public int LastItem => Math.Min(Page * PageSize, TotalCount);

    public Category? ActiveCategory => CategoryId is null
        ? null
        : Categories.FirstOrDefault(c => c.CategoryId == CategoryId);

    public string Heading => ActiveCategory?.CategoryName ?? "All footwear";
    public string Lead => ActiveCategory?.Description ?? "Boots, loafers, sneakers and football boots.";

    public bool HasFilters =>
        !string.IsNullOrWhiteSpace(Search) || CategoryId is not null ||
        !string.IsNullOrWhiteSpace(Gender) || Sort != ProductSort.Featured;
}
