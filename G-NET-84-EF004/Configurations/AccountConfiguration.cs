using G_NET_84_EF04.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace G_NET_84_EF04.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.HasKey(a => a.AccountNumber);

        builder.Property(a => a.AccountNumber)
               .HasMaxLength(20);

        builder.Property(a => a.CurrentBalance)
               .HasColumnType("decimal(18,2)");

        builder.Property(a => a.AccountType)
               .HasConversion<string>()
               .HasMaxLength(20);

        builder.Property(a => a.OpeningDate)
               .HasColumnType("date");

        builder.Property(a => a.BranchCode)
               .IsRequired()
               .HasMaxLength(20);
        builder.HasMany(a => a.Transactions)
               .WithOne(t => t.Account)
               .HasForeignKey(t => t.AccountNumber)
               .IsRequired()
               .OnDelete(DeleteBehavior.Restrict);
    }
}