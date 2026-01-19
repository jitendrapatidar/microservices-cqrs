using Microsoft.EntityFrameworkCore;
using ECom.Domain.Entities;
using ECom.Infrastructure.Persistence;
using ECom.Application.Interfaces.Repositorys;

namespace ECom.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly ECommDbContext _context;

    public OrderRepository(ECommDbContext context)
    {
        _context = context;
    }

    public async Task<List<Order>> GetPagedAsync(int page, int pageSize)
    {
        return await _context.Orders
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<int> CountAsync()
    {
        return await _context.Orders.CountAsync();
    }

    public async Task AddAsync(Order order)
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Order>> GetAllAsync()
    {
        return await _context.Orders.AsNoTracking().ToListAsync();
    }
}
