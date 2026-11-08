using G_NET_84_EF04.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace G_NET_84_EF04.Configurations;

public class ManagerConfiguration : IEntityTypeConfiguration<Manager>
{
    public void Configure(EntityTypeBuilder<Manager> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.FullName)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(m => m.Email)
               .IsRequired()
               .HasMaxLength(150);

        builder.HasIndex(m => m.Email)
               .IsUnique();

        builder.Property(m => m.PhoneNumber)
               .IsRequired()
               .HasMaxLength(20);

        builder.Property(m => m.HireDate)
               .HasColumnType("date");

        // Seed data
        builder.HasData(
                new Manager
                {
                    Id = 1,
                    FullName = "Omar Hassan",
                    Email = "omar.hassan@nationalbank.com",
                    PhoneNumber = "01011111111",
                    HireDate = new DateTime(2018, 3, 1)
                },
                new Manager
                {
                    Id = 2,
                    FullName = "Sara Mahmoud",
                    Email = "sara.mahmoud@nationalbank.com",
                    PhoneNumber = "01022222222",
                    HireDate = new DateTime(2020, 7, 15)
                },
                new Manager
                {
                    Id = 3,
                    FullName = "Khaled Ibrahim",
                    Email = "khaled.ibrahim@nationalbank.com",
                    PhoneNumber = "01033333333",
                    HireDate = new DateTime(2021, 1, 10)
                }
            );
    }
}
