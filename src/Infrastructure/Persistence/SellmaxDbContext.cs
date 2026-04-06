using System;
using System.Reflection;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class SellmaxDbContext : DbContext
{
  public SellmaxDbContext(DbContextOptions<SellmaxDbContext> options) : base(options)
  {

  }

  public DbSet<Order> Orders { get; set; }
  public DbSet<User> Users { get; set; }
  public DbSet<CreditCard> CreditCards { get; set; }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
  }
}
