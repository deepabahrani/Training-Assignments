using eCommerce.Domain;

namespace eCommerce.Mvc.UI.Models;

public class ProductListViewModel
{
    public List<Product> Products { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public string? Query { get; set; }
    public int? CategoryId { get; set; }
    public string? Gender { get; set; }
    public string? Sort { get; set; }

    public Category? ActiveCategory => CategoryId is null ? null : Categories.FirstOrDefault(c => c.CategoryId == CategoryId);
    public bool HasFilters => !string.IsNullOrWhiteSpace(Query) || CategoryId.HasValue || !string.IsNullOrWhiteSpace(Gender);
}
