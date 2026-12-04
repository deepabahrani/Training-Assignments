using eCommerce.Application.Contracts;
using eCommerce.Domain;

namespace eCommerce.Application.Services;

public class OrdersService
{
    private readonly IOrderRepository _orders;

    public OrdersService(IOrderRepository orders) => _orders = orders;

    public Task<Order> CreateOrderAsync(Order order) => _orders.CreateAsync(order);
    public Task<Order?> GetForUserAsync(int orderId, string userId) => _orders.GetForUserAsync(orderId, userId);
    public Task<Order?> GetByGatewayOrderIdAsync(string gatewayOrderId, string userId) => _orders.GetByGatewayOrderIdAsync(gatewayOrderId, userId);
    public Task<List<Order>> GetAllForUserAsync(string userId) => _orders.GetAllForUserAsync(userId);
    public Task SetGatewayOrderIdAsync(int orderId, string gatewayOrderId) => _orders.SetGatewayOrderIdAsync(orderId, gatewayOrderId);
    public Task<bool> MarkPaidAsync(int orderId, string paymentId) => _orders.MarkPaidAsync(orderId, paymentId);
    public Task MarkFailedAsync(int orderId) => _orders.MarkFailedAsync(orderId);
}
