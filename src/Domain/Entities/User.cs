using System;
using System.Security.Cryptography;

namespace Domain;

public class User : BaseEntity
{
  public User(string name, int age, DateTime birth)
  {
    Name = name;
    Age = age;
    Birth = birth;
  }

  public string Name { get; private set; }
  public int Age { get; private set; }
  public DateTime Birth { get; private set; }
  public ICollection<Order> Orders { get; private set; } = new List<Order>();
  public ICollection<CreditCard> CreditCards { get; private set; } = new List<CreditCard>();

  public Order CreateOrder(string description)
    => new Order(Id, description);
}
