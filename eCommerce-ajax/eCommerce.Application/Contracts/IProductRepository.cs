using eCommerce.Application.Models;
using eCommerce.Domain;

namespace eCommerce.Application.Contracts;

/// <summary>
/// Product-specific queries. Keeping them here (instead of "if T is Product" checks inside the
/// generic repository) means the generic repository stays generic and each query is easy to find.
/// </summary>
public interface IProductRepository : ICommonRepository<Product>
{
    /// <summary>Filtered and sorted list, optionally limited with <see cref="ProductQuery.Take"/>.</summary>
    Task<List<Product>> SearchAsync(ProductQuery query);

    /// <summary>Same filters and sorting, but only one page is read from the database (Skip/Take).</summary>
    Task<PagedResult<Product>> SearchPagedAsync(ProductQuery query);

    Task<List<Product>> GetFeaturedAsync(int take);

    Task<List<Product>> GetByIdsAsync(IReadOnlyCollection<int> ids);
}
