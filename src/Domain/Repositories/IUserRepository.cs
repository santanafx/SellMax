namespace Domain.Repositories;

public interface IUserRepository
{
  Task<User?> GetByIdAsync(int id);
  Task CreateAsync(User user);
}
