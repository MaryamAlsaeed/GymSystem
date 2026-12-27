using GymSys.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSys.Configurations
{
    public class MemberConfiguration : IEntityTypeConfiguration<Member>, GymUserConfiguration
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.CreatedAt)
                .HasColumnName("JoinDate")
                .HasColumnType(DateTime.Now)
                .HasDefaultValueSql("GETDATE()")
        }
    }
}
