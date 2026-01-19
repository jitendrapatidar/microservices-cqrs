using ECom.Domain.Entities;

namespace ECom.Application.Interfaces.Repositorys;

public interface IOrderRepository
{
    Task AddAsync(Order order);

    Task<List<Order>> GetAllAsync();

    Task<List<Order>> GetPagedAsync(int page, int pageSize);

    Task<int> CountAsync();
}
//public interface IOrderRepository
//{
//    Task AddAsync(Order order);
//    Task<List<Order>> GetAllAsync();
//}
