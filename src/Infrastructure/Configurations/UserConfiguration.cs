using System;
using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
  public void Configure(EntityTypeBuilder<User> builder)
  {
    builder
    .HasKey(u => u.Id);

    builder
    .HasMany(u => u.CreditCards)
    .WithOne()
    .HasForeignKey(c => c.UserId);
  }
}
