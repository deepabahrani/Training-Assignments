using eCommerce.Application.Contracts;
using eCommerce.Dal;
using eCommerce.Domain;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Infrastructure;

public class OrderRepository : IOrderRepository
{
    private readonly ECommerceDbContext _db;

    public OrderRepository(ECommerceDbContext db) => _db = db;

    public async Task<Order> CreateAsync(Order order)
    {
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();
        return order;
    }

    public async Task<Order?> GetForUserAsync(int orderId, string userId) =>
        await _db.Orders.AsNoTracking().Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.OrderId == orderId && o.UserId == userId);

    public async Task<Order?> GetByGatewayOrderIdAsync(string gatewayOrderId, string userId) =>
        await _db.Orders.AsNoTracking().Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.RazorpayOrderId == gatewayOrderId && o.UserId == userId);

    public async Task<List<Order>> GetAllForUserAsync(string userId) =>
        await _db.Orders.AsNoTracking().Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

    public async Task SetGatewayOrderIdAsync(int orderId, string gatewayOrderId)
    {
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.OrderId == orderId);
        if (order is null) return;
        order.RazorpayOrderId = gatewayOrderId;
        await _db.SaveChangesAsync();
    }

    /// <summary>Marks the order paid and reduces stock in ONE SaveChanges (one transaction).</summary>
    public async Task<bool> MarkPaidAsync(int orderId, string paymentId)
    {
        var order = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.OrderId == orderId);
        if (order is null) return false;
        if (order.Status == OrderStatus.Paid) return true;   // already done (safe to call twice)

        order.Status = OrderStatus.Paid;
        order.RazorpayPaymentId = paymentId;
        order.PaidOn = DateTime.Now;

        var productIds = order.Items.Select(i => i.ProductId).ToList();
        var products = await _db.Products.Where(p => productIds.Contains(p.ProductId)).ToListAsync();
        foreach (var item in order.Items)
        {
            var product = products.FirstOrDefault(p => p.ProductId == item.ProductId);
            if (product is not null)
                product.Quantity = Math.Max(0, product.Quantity - item.Quantity);
        }

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task MarkFailedAsync(int orderId)
    {
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.OrderId == orderId);
        if (order is null || order.Status != OrderStatus.Pending) return;
        order.Status = OrderStatus.Failed;
        await _db.SaveChangesAsync();
    }
}
