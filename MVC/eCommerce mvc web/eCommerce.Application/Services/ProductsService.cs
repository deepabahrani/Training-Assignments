using eCommerce.Application.Contracts;
using eCommerce.Domain;

namespace eCommerce.Application.Services;

public class ProductsService
{
    private readonly IProductRepository _products;

    public ProductsService(IProductRepository products) => _products = products;

    public Task<List<Product>> GetAllProductsAsync() => _products.GetAllAsync();

    public Task<Product?> GetProductDetails(int id) => _products.GetDetailsAsync(id);

    public Task<List<Product>> SearchAsync(ProductQuery query) => _products.SearchAsync(query);

    public Task<List<Product>> GetByIdsAsync(IEnumerable<int> ids) => _products.GetByIdsAsync(ids);

    public Task<List<Product>> GetFeaturedAsync(int count = 8) => _products.GetFeaturedAsync(count);

    public Task<List<Product>> GetRelatedAsync(int categoryId, int excludeProductId, int count = 4) =>
        _products.GetRelatedAsync(categoryId, excludeProductId, count);

    public async Task<int> InsertProduct(Product product)
    {
        await _products.InsertAsync(product);
        return await _products.SavesChangesAsync();
    }
}
