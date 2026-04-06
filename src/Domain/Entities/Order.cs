using System;

namespace Domain;

public class Order : BaseEntity
{
  public Order(string description)
  {
    Description = description;
    CreatedAt = DateTime.Now;
  }
  public int UserId { get; private set; }
  public User User { get; private set; }
  public string Description { get; private set; }
  public DateTime CreatedAt { get; private set; }
}
