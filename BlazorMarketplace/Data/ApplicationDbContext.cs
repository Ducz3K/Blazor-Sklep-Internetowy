using Microsoft.EntityFrameworkCore;
namespace BlazorMarketplace.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Advertisement> Advertisements { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Konfiguracja modelu
            modelBuilder.Entity<Advertisement>()
                .Property(a => a.Price)
                .HasPrecision(10, 2);

            // Dodajemy przykładowe dane
            modelBuilder.Entity<Advertisement>().HasData(
                new Advertisement
                {
                    Id = 1,
                    Title = "Rower górski",
                    Description = "Praktycznie nowy rower górski, używany tylko kilka razy.",
                    Price = 1500.00m,
                    CreatedDate = DateTime.Now.AddDays(-5)
                },
                new Advertisement
                {
                    Id = 2,
                    Title = "iPhone 13",
                    Description = "iPhone 13 w dobrym stanie, bateria na poziomie 89%.",
                    Price = 2999.00m,
                    CreatedDate = DateTime.Now.AddDays(-2)
                },
                new Advertisement
                {
                    Id = 3,
                    Title = "Sofa narożna",
                    Description = "Wygodna sofa narożna, kolor szary, stan bardzo dobry.",
                    Price = 1200.00m,
                    CreatedDate = DateTime.Now.AddDays(-10)
                }
            );
        }
    }
}