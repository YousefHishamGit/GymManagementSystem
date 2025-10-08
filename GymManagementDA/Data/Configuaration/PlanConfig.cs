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
    internal class PlanConfig : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(x => x.Name).HasColumnType("varchar")
                 .HasMaxLength(30);
            builder.Property(x => x.Description).HasColumnType("varchar")
                .HasMaxLength(100);
            builder.Property(X => X.Price).HasPrecision(10, 2);
            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("CK_PlanDuration", "DurationDays Between 1 and 365");

            });

        }
    }
}
