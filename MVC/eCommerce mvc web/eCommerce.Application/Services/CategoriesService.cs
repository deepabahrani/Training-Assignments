using eCommerce.Application.Contracts;
using eCommerce.Domain;

namespace eCommerce.Application.Services;

public class CategoriesService
{
    private readonly ICommonRepository<Category> _categories;

    public CategoriesService(ICommonRepository<Category> categories) => _categories = categories;

    public async Task<List<Category>> GetAllCategoriesAsync() =>
        (await _categories.GetAllAsync()).OrderBy(c => c.CategoryName).ToList();

    public Task<Category?> GetCategoryDetails(int id) => _categories.GetDetailsAsync(id);

    public async Task<int> InsertCategory(Category category)
    {
        await _categories.InsertAsync(category);
        return await _categories.SavesChangesAsync();
    }
}
