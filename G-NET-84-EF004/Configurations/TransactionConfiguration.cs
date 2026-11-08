using G_NET_84_EF04.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace G_NET_84_EF04.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.HasKey(t => t.TransactionNumber);

        builder.Property(t => t.TransactionNumber)
               .ValueGeneratedOnAdd();

        builder.Property(t => t.TransactionDate)
               .HasColumnType("datetime2");

        builder.Property(t => t.Amount)
               .HasColumnType("decimal(18,2)");

        builder.Property(t => t.TransactionType)
               .HasConversion<string>()
               .HasMaxLength(20);

        builder.Property(t => t.Note)
               .HasMaxLength(250);

        builder.Property(t => t.AccountNumber)
               .IsRequired()
               .HasMaxLength(20);
    }
}