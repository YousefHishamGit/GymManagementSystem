using GymManagementDA.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDA.Data.Context
{
    public class GymMagementDbContext :IdentityDbContext<ApplicationUser>

    {
        //dbset
        
        public DbSet<Member> Members { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<HealthRecord> HealthRecords { get; set; }
        public DbSet<Session > Sessions { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Plan>   Plans { get; set; }
        public DbSet<MemberShip> MemberShips { get; set; }
        public DbSet<MemberSession> MemberSessions { get; set; }




        public GymMagementDbContext(DbContextOptions<GymMagementDbContext> options) : base(options) { }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=. ; Database=GymManagement ; Trusted_Connect = true; TrustServerCertificate = true ");
        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            modelBuilder.Entity<ApplicationUser>(Ap =>
            {
                Ap.Property(a => a.FisrtName).HasColumnType("varchar").HasMaxLength(50).IsRequired();
                Ap.Property(a => a.LastName).HasColumnType("varchar").HasMaxLength(50).IsRequired();
            });
        }
    }
}
