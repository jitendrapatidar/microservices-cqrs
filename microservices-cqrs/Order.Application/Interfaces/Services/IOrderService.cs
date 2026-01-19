using ECom.Domain.Entities;

namespace ECom.Application.Interfaces.Services;

public interface IOrderService
{
    Task<Guid> CreateOrderAsync(string customerName, decimal amount);

    Task<List<Order>> GetOrdersAsync();

    Task<List<Order>> GetPagedOrdersAsync(int page, int pageSize);

    Task<int> GetTotalCountAsync();
}