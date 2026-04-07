using Domain;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
  private readonly SellmaxDbContext _context;

  public OrderRepository(SellmaxDbContext context)
  {
    _context = context;
  }

  public async Task<Order?> GetByIdAsync(int id)
      => await _context.Orders.FirstOrDefaultAsync(o => o.Id == id);

  public async Task CreateAsync(Order order)
  {
    await _context.Orders.AddAsync(order);
    await _context.SaveChangesAsync();
  }
}
