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
    internal class TrainerConfig :GymUserConfig<Trainer> ,IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            base.Configure(builder);
            builder.Property(x => x.CreatedAt).HasColumnName("HireDate")
                        .HasDefaultValueSql("GETDATE()");
        }
    }
}
