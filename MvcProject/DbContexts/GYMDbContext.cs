using Microsoft.EntityFrameworkCore;
using MvcProject.Models;

namespace MvcProject.DbContexts
{
    public class GYMDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=GYMDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        public DbSet<Plan> Plans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new Configurations.planConfiguration());
        }
    }
}