using GymSys.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSys.Configurations
{
    public class GymUserConfiguration : IEntityTypeConfiguration<GymUser>
    {
        public void Configure(EntityTypeBuilder<GymUser> builder)
        {
            builder.Property(x => x.Name).HasColumnType("nvarchar").HasMaxLength(50).IsRequired();

            builder.Property(x => x.Phone).HasColumnName("PhoneNumber").HasColumnType("nvarchar").HasMaxLength(15).IsRequired();

            builder.Property(x => x.Email).HasColumnType("nvarchar").HasMaxLength(50).IsRequired();

            builder.HasIndex(x => x.Phone).IsUnique();

            builder.HasIndex(x => x.Email).IsUnique();

            builder.ComplexProperty(
                x => x.Address);

            // -%@_%._%
            builder.ToTable(tb =>{
                tb.HasCheckConstraint("CheckEmail", "Email LIKE '%_@_%._%'");
                tb.HasCheckConstraint("CheckPhone", "Len(PhoneNumber) = 11 And PhoneNumber LIKE '012% or PhoneNumber LIKE '015%' or PhoneNumber LIKE '010%'");
            });

        }
    }
}
