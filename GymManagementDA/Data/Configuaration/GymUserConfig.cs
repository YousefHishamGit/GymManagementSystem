using GymManagementDA.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDA.Data.Configuaration
{
    internal class GymUserConfig<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(x => x.Email).HasColumnType("varchar").HasMaxLength(100);
            builder.HasIndex(x => x.Email).IsUnique();
            builder.Property(x => x.Phone).HasColumnType("varchar").HasMaxLength(11);
            builder.HasIndex(x => x.Phone).IsUnique();
            builder.ToTable(tb =>
            {

                tb.HasCheckConstraint("CK_GymUserEmail", "Email Like '_%@_%._%' ");
                tb.HasCheckConstraint("CK_GymUserPhone", "Phone Like '01%' and Phone Not Like '%[^0-9]%' ");


            });
            builder.OwnsOne(x => x.Address, AddressBuilder =>
            {
                AddressBuilder.Property(x => x.Street)
                              .HasColumnName("Street").HasColumnType("varchar").HasMaxLength(30);
                AddressBuilder.Property(x => x.City)
              .HasColumnName("City").HasColumnType("varchar").HasMaxLength(30);

                AddressBuilder.Property(x => x.BuildingNumber)
             .HasColumnName("BuildingNumber");
            });
        }



        }
}
