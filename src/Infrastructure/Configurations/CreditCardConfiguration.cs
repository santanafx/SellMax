using System;
using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure;

public class CreditCardConfiguration : IEntityTypeConfiguration<CreditCard>
{
  public void Configure(EntityTypeBuilder<CreditCard> builder)
  {
    builder
    .HasKey(c => c.Id);
  }
}
