using eCommerce.Application.Contracts;
using eCommerce.Application.Models;
using eCommerce.Domain;

namespace eCommerce.Application.Services;

public class ProductsService
{
    private const int MaxSearchLength = 100;
    private const int MaxBagLookup = 100;

    private readonly IProductRepository _productRepository;

    public ProductsService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public Task<List<Product>> GetAllProductsAsync() => _productRepository.GetAllAsync();

    public Task<Product?> GetProductDetails(int id) => _productRepository.GetDetailsAsync(id);

    private const int DefaultPageSize = 12;
    private const int MaxPageSize = 48;

    /// <summary>Filtered + sorted list (no paging). Inputs are trimmed and length-limited here.</summary>
    public Task<List<Product>> SearchProductsAsync(ProductQuery query) =>
        _productRepository.SearchAsync(Normalize(query));

    /// <summary>Filtered + sorted + paged list for the shop page. Page and page size are kept in a safe range.</summary>
    public Task<PagedResult<Product>> SearchProductsPagedAsync(ProductQuery query) =>
        _productRepository.SearchPagedAsync(Normalize(query));

    private static ProductQuery Normalize(ProductQuery query)
    {
        var search = query.Search?.Trim();
        if (search is { Length: > MaxSearchLength })
            search = search[..MaxSearchLength];

        var gender = query.Gender?.Trim();

        return new ProductQuery
        {
            Search = string.IsNullOrWhiteSpace(search) ? null : search,
            CategoryId = query.CategoryId,
            Gender = string.IsNullOrWhiteSpace(gender) ? null : gender,
            Sort = query.Sort,
            Take = query.Take,
            Page = Math.Max(1, query.Page),
            PageSize = Math.Clamp(query.PageSize ?? DefaultPageSize, 1, MaxPageSize)
        };
    }

    public Task<List<Product>> GetFeaturedProductsAsync(int take = 8) =>
        _productRepository.GetFeaturedAsync(take);

    /// <summary>Same-category suggestions for the details page, excluding the product being viewed.</summary>
    public async Task<List<Product>> GetRelatedProductsAsync(Product product, int take = 4)
    {
        var sameCategory = await _productRepository.SearchAsync(new ProductQuery
        {
            CategoryId = product.CategoryId,
            Sort = ProductSort.TopRated,
            Take = take + 1
        });

        return sameCategory.Where(p => p.ProductId != product.ProductId).Take(take).ToList();
    }

    /// <summary>Used by the bag page to turn the ids saved in the browser into real product data.</summary>
    public async Task<List<Product>> GetProductsByIdsAsync(IEnumerable<int> ids)
    {
        var distinct = ids.Where(id => id > 0).Distinct().Take(MaxBagLookup).ToList();
        if (distinct.Count == 0)
            return new List<Product>();

        return await _productRepository.GetByIdsAsync(distinct);
    }

    public async Task<int> InsertProduct(Product product)
    {
        await _productRepository.InsertAsync(product);
        return await _productRepository.SaveChangesAsync();
    }
}
