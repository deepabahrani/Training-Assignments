using eCommerce.Application.Contracts;
using eCommerce.Dal;
using eCommerce.Domain;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Infrastructure;

public class ProductRepository : CommonRepository<Product>, IProductRepository
{
    public ProductRepository(ECommerceDbContext db) : base(db) { }

    // Read queries always include the category and are untracked.
    private IQueryable<Product> ReadQuery() =>
        Db.Products.AsNoTracking().Include(p => p.Category);

    public override async Task<List<Product>> GetAllAsync() =>
        await ReadQuery().OrderBy(p => p.ProductName).ToListAsync();

    public override async Task<Product?> GetDetailsAsync(int id) =>
        await ReadQuery().FirstOrDefaultAsync(p => p.ProductId == id);

    public async Task<List<Product>> SearchAsync(ProductQuery query)
    {
        var products = ReadQuery();

        if (query.CategoryId is int categoryId)
            products = products.Where(p => p.CategoryId == categoryId);

        if (!string.IsNullOrWhiteSpace(query.Gender))
        {
            var gender = query.Gender.Trim();
            products = products.Where(p => p.Gender == gender || p.Gender == "Unisex");
        }

        if (!string.IsNullOrWhiteSpace(query.Term))
        {
            var term = query.Term.Trim();
            products = products.Where(p =>
                p.ProductName.Contains(term) ||
                p.Description.Contains(term) ||
                p.ShoeType.Contains(term) ||
                p.Category.CategoryName.Contains(term));
        }

        // Sorting uses UnitPrice * (100 - Discount) because DiscountedPrice is not a DB column.
        products = query.Sort switch
        {
            "price-asc" => products.OrderBy(p => p.UnitPrice * (100 - p.Discount)),
            "price-desc" => products.OrderByDescending(p => p.UnitPrice * (100 - p.Discount)),
            "rating" => products.OrderByDescending(p => p.Rating).ThenByDescending(p => p.ReviewCount),
            "discount" => products.OrderByDescending(p => p.Discount),
            _ => products.OrderBy(p => p.ProductName)
        };

        return await products.ToListAsync();
    }

    public async Task<List<Product>> GetByIdsAsync(IEnumerable<int> ids)
    {
        var idList = ids.Distinct().ToList();
        if (idList.Count == 0) return new List<Product>();
        return await ReadQuery().Where(p => idList.Contains(p.ProductId)).ToListAsync();
    }

    public async Task<List<Product>> GetFeaturedAsync(int count) =>
        await ReadQuery()
            .Where(p => p.Quantity > 0)
            .OrderByDescending(p => p.Rating).ThenByDescending(p => p.ReviewCount)
            .Take(count)
            .ToListAsync();

    public async Task<List<Product>> GetRelatedAsync(int categoryId, int excludeProductId, int count) =>
        await ReadQuery()
            .Where(p => p.CategoryId == categoryId && p.ProductId != excludeProductId)
            .OrderByDescending(p => p.Rating)
            .Take(count)
            .ToListAsync();
}
