using ECom.Application.Interfaces;
using ECom.Application.Interfaces.Repositorys;
using ECom.Application.Interfaces.Services;
using ECom.Domain.Entities;
using ECom.Domain.ValueObjects;

namespace ECom.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;

    public OrderService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    // CREATE ORDER
    public async Task<Guid> CreateOrderAsync(string customerName, decimal amount)
    {
        var name = new CustomerName(customerName);
        var money = new Money(amount);

        var order = new Order(name, money);

        await _orderRepository.AddAsync(order);

        return order.Id;
    }

    // GET ORDERS
    public async Task<List<Order>> GetOrdersAsync()
    {
        return await _orderRepository.GetAllAsync();
    }

    public async Task<List<Order>> GetPagedOrdersAsync(int page, int pageSize)
    {
        return await _orderRepository.GetPagedAsync(page, pageSize);
    }

    public async Task<int> GetTotalCountAsync()
    {
        return await _orderRepository.CountAsync();
    }

}
