using eCommerce.Application.Contracts;
using eCommerce.Domain;

namespace eCommerce.Application.Services;

public class CategoriesService
{
    private readonly ICommonRepository<Category> _categoryRepository;

    public CategoriesService(ICommonRepository<Category> categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public Task<List<Category>> GetAllCategoriesAsync() => _categoryRepository.GetAllAsync();

    public Task<Category?> GetCategoryDetails(int id) => _categoryRepository.GetDetailsAsync(id);

    public async Task<int> InsertCategory(Category category)
    {
        await _categoryRepository.InsertAsync(category);
        return await _categoryRepository.SaveChangesAsync();
    }
}
