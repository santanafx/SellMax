namespace Domain.Repositories;

public interface ICreditCardRepository
{
  Task<CreditCard?> GetByIdAsync(int id);
  Task CreateAsync(CreditCard creditCard);
}
