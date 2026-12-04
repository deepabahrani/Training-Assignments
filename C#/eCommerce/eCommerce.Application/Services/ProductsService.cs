using eCommerce.Domain;
using eCommerce.Application.Contracts;

namespace eCommerce.Application.Services;

public class ProductsService
{
    private readonly ICommonRepository<Product> _productRepository;

    public ProductsService(ICommonRepository<Product> productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        return await _productRepository.GetAllAsync();
    }

    public async Task<Product> GetProductDetails(int id)
    {
        return await _productRepository.GetDetailsAsync(id);
    }

    public async Task<int> InsertProduct(Product product)
    {
        await _productRepository.InsertAsync(product);
        return await _productRepository.SavesChangesAsync();
    }

}