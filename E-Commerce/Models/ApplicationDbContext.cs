using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().HasData(
                new Category { id = 1, Name = "Watch N2", Description="Casio Handmade watch" },
                new Category { id = 2, Name = "iPhone 11", Description= "iPhone 11 red color 128G 4G RAM"}
                );
        }

    }
}
