using System;

namespace Domain;

public abstract class BaseEntity //nao consigo isntanciar diretamente
{
  protected BaseEntity() { }
  public int Id { get; private set; }
}
