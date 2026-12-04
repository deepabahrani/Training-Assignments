using eCommerce.Domain;

namespace eCommerce.Application.Contracts;

public interface IOrderRepository
{
    Task<Order> CreateAsync(Order order);
    Task<Order?> GetForUserAsync(int orderId, string userId);
    Task<Order?> GetByGatewayOrderIdAsync(string gatewayOrderId, string userId);
    Task<List<Order>> GetAllForUserAsync(string userId);
    Task SetGatewayOrderIdAsync(int orderId, string gatewayOrderId);
    Task<bool> MarkPaidAsync(int orderId, string paymentId);
    Task MarkFailedAsync(int orderId);
}
