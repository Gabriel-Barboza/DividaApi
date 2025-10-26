using Microsoft.EntityFrameworkCore;
using DividaApi.Models; 

namespace DividaApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Divida> Dividas { get; set; }
        public DbSet<Contribuinte> Contribuintes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Divida>()
                .Property(d => d.Tipo)
                .HasConversion<string>();
        }
    }
}