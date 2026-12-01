using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Data.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name)
               .HasColumnType("varchar")
               .HasMaxLength(50);

            builder.Property(x => x.Phone)
                .HasColumnType("varchar")
                .HasMaxLength(11);

            builder.HasIndex(x => x.Phone).IsUnique();
            builder.HasIndex(x => x.Email).IsUnique();

            builder.ComplexProperty(x => x.Address);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CheckEmail", "Email Like '_%@_%._%'");
                t.HasCheckConstraint(
                        "CheckPhone",
                        "Len(Phone) = 11 AND (Phone Like '010%' OR Phone Like '011%' OR Phone Like '012%' OR Phone Like '015%')"
                    );
            });
        }
    }
}
