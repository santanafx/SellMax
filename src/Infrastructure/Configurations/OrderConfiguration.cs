using System;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
  public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Order> builder)
  {
    builder
   .HasKey(o => o.Id);
    builder
    .HasOne(o => o.User)
    .WithMany(u => u.Orders)
    .HasForeignKey(o => o.UserId);
  }
}
