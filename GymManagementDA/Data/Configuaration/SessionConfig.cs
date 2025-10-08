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
    internal class SessionConfig : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("CK_SessionCapacity", "Capacity Between 1 and 25");
                tb.HasCheckConstraint("CK_SessionEndDate", "EndDate > StartDate");

            });

            builder.HasOne(x => x.Category).WithMany(x => x.sessions)
                    .HasForeignKey(x => x.CategoryId);

            builder.HasOne(x => x.Trainer).WithMany(x => x.TrainerSessions)
                   .HasForeignKey(x => x.TrainerId);
        }
    }
}
