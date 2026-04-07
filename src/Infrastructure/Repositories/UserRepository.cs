using Domain;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
  private readonly SellmaxDbContext _context;

  public UserRepository(SellmaxDbContext context)
  {
    _context = context;
  }

  public async Task<User?> GetByIdAsync(int id)
      => await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

  public async Task CreateAsync(User user)
  {
    await _context.Users.AddAsync(user);
    await _context.SaveChangesAsync();
  }
}
