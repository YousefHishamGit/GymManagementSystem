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
    internal class HealthRecordConfig : IEntityTypeConfiguration<HealthRecord>
    {
        void IEntityTypeConfiguration<HealthRecord>.Configure(EntityTypeBuilder<HealthRecord> builder)
        {
            builder.ToTable("Members").HasKey(x=> x.Id);
            builder.Ignore(x => x.CreatedAt);
            builder.HasOne<Member>().WithOne(x => x.HealthRecord)
                        .HasForeignKey<HealthRecord>(x => x.Id);
           
        }
    }
}
