using System;
using System.Security.Cryptography;

namespace Domain;

public class User : BaseEntity
{
  public string Name { get; private set; }
  public int Age { get; private set; }
  public DateTime Birth { get; private set; }
  public ICollection<Order> Orders { get; private set; } = new List<Order>();
  public ICollection<CreditCard> CreditCards { get; private set; } = new List<CreditCard>();
}
