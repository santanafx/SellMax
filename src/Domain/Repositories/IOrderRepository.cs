namespace Domain.Repositories;

public interface IOrderRepository
{
  Task<Order?> GetByIdAsync(int id);
  Task CreateAsync(Order order);
}
