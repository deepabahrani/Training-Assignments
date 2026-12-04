using eCommerce.Domain;

namespace eCommerce.Application.Contracts;

/// <summary>Filter options for browsing the catalogue.</summary>
public record ProductQuery(string? Term = null, int? CategoryId = null, string? Gender = null, string? Sort = null);

public interface IProductRepository : ICommonRepository<Product>
{
    Task<List<Product>> SearchAsync(ProductQuery query);
    Task<List<Product>> GetByIdsAsync(IEnumerable<int> ids);
    Task<List<Product>> GetFeaturedAsync(int count);
    Task<List<Product>> GetRelatedAsync(int categoryId, int excludeProductId, int count);
}
