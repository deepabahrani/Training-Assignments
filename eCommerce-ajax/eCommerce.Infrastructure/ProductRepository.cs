using eCommerce.Application.Contracts;
using eCommerce.Application.Models;
using eCommerce.Dal;
using eCommerce.Domain;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Infrastructure;

public class ProductRepository : CommonRepository<Product>, IProductRepository
{
    public ProductRepository(ECommerceDbContext dbContext) : base(dbContext)
    {
    }

    // Every product screen shows the category name, so always load it with the product.
    private IQueryable<Product> ProductsWithCategory => _dbContext.Products.Include(p => p.Category);

    public override async Task<List<Product>> GetAllAsync() =>
        await ProductsWithCategory.AsNoTracking().OrderBy(p => p.ProductName).ToListAsync();

    public override async Task<Product?> GetDetailsAsync(int id) =>
        await ProductsWithCategory.FirstOrDefaultAsync(p => p.ProductId == id);

    public async Task<List<Product>> SearchAsync(ProductQuery query)
    {
        IQueryable<Product> ordered = ApplySort(ApplyFilters(ProductsWithCategory.AsNoTracking(), query), query.Sort);

        if (query.Take is int take and > 0)
            ordered = ordered.Take(take);

        return await ordered.ToListAsync();
    }

    public async Task<PagedResult<Product>> SearchPagedAsync(ProductQuery query)
    {
        var pageSize = Math.Clamp(query.PageSize ?? 12, 1, 100);
        var filtered = ApplyFilters(ProductsWithCategory.AsNoTracking(), query);

        // Two small queries: COUNT(*) for the pager, then only the rows of the requested page.
        var total = await filtered.CountAsync();
        var lastPage = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        var page = Math.Clamp(query.Page, 1, lastPage);

        var items = await ApplySort(filtered, query.Sort)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Product> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
    }

    public async Task<List<Product>> GetFeaturedAsync(int take) =>
        await ProductsWithCategory
            .AsNoTracking()
            .Where(p => p.Quantity > 0)
            .OrderByDescending(p => p.Rating)
            .ThenByDescending(p => p.ReviewCount)
            .Take(take)
            .ToListAsync();

    public async Task<List<Product>> GetByIdsAsync(IReadOnlyCollection<int> ids)
    {
        var idList = ids.ToList();
        return await ProductsWithCategory
            .AsNoTracking()
            .Where(p => idList.Contains(p.ProductId))
            .ToListAsync();
    }

    // ---- shared by SearchAsync and SearchPagedAsync ------------------------------------------

    private static IQueryable<Product> ApplyFilters(IQueryable<Product> products, ProductQuery query)
    {
        if (query.CategoryId is int categoryId)
            products = products.Where(p => p.CategoryId == categoryId);

        if (!string.IsNullOrWhiteSpace(query.Gender))
        {
            var gender = query.Gender;
            products = products.Where(p => p.Gender == gender);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search;
            products = products.Where(p =>
                p.ProductName.Contains(term) ||
                p.Description.Contains(term) ||
                p.Category.CategoryName.Contains(term));
        }

        return products;
    }

    // Price ordering uses UnitPrice * (100 - Discount): same order as the discounted price, and no
    // division for the database to translate. The final ThenBy(ProductId) matters for paging: without
    // a unique tie-breaker, rows with equal values can jump between pages.
    private static IOrderedQueryable<Product> ApplySort(IQueryable<Product> products, ProductSort sort) => sort switch
    {
        ProductSort.PriceLowHigh => products.OrderBy(p => p.UnitPrice * (100 - p.Discount)).ThenBy(p => p.ProductId),
        ProductSort.PriceHighLow => products.OrderByDescending(p => p.UnitPrice * (100 - p.Discount)).ThenBy(p => p.ProductId),
        ProductSort.TopRated => products.OrderByDescending(p => p.Rating).ThenByDescending(p => p.ReviewCount).ThenBy(p => p.ProductId),
        ProductSort.BiggestDiscount => products.OrderByDescending(p => p.Discount).ThenByDescending(p => p.Rating).ThenBy(p => p.ProductId),
        _ => products.OrderByDescending(p => p.Quantity > 0).ThenByDescending(p => p.ReviewCount).ThenBy(p => p.ProductName).ThenBy(p => p.ProductId)
    };
}
