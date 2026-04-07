using Domain;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CreditCardRepository : ICreditCardRepository
{
  private readonly SellmaxDbContext _context;

  public CreditCardRepository(SellmaxDbContext context)
  {
    _context = context;
  }

  public async Task<CreditCard?> GetByIdAsync(int id)
      => await _context.CreditCards.FirstOrDefaultAsync(c => c.Id == id);

  public async Task CreateAsync(CreditCard creditCard)
  {
    await _context.CreditCards.AddAsync(creditCard);
    await _context.SaveChangesAsync();
  }
}
