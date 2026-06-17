using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SportEquipmentRental.Models;

namespace SportEquipmentRental.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Equipment> Equipment { get; set; }
        public DbSet<Reservation> Reservations { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Przykładowe dane startowe (seed) - sprzęt sportowy
            builder.Entity<Equipment>().HasData(
                new Equipment
                {
                    Id = 1,
                    Name = "Rower górski Trek",
                    Description = "Rower górski, rama 19', hamulce hydrauliczne, idealny na trasy terenowe.",
                    Category = "Rowery",
                    PricePerDay = 50,
                    TotalQuantity = 5,
                    ImageUrl = "/images/rower.jpg",
                    IsActive = true
                },
                new Equipment
                {
                    Id = 2,
                    Name = "Narty Rossignol",
                    Description = "Narty zjazdowe dla średnio zaawansowanych, długość 170cm, wraz z kijkami.",
                    Category = "Narty i Snowboard",
                    PricePerDay = 70,
                    TotalQuantity = 8,
                    ImageUrl = "/images/narty.jpg",
                    IsActive = true
                },
                new Equipment
                {
                    Id = 3,
                    Name = "Kajak dwuosobowy",
                    Description = "Kajak turystyczny dla 2 osób, w komplecie kamizelki i wiosła.",
                    Category = "Sporty wodne",
                    PricePerDay = 90,
                    TotalQuantity = 3,
                    ImageUrl = "/images/kajak.jpg",
                    IsActive = true
                },
                new Equipment
                {
                    Id = 4,
                    Name = "Namiot 4-osobowy",
                    Description = "Namiot trekkingowy, wodoodporny, łatwy montaż.",
                    Category = "Camping",
                    PricePerDay = 30,
                    TotalQuantity = 10,
                    ImageUrl = "/images/namiot.jpg",
                    IsActive = true
                },
                new Equipment
                {
                    Id = 5,
                    Name = "Deska SUP",
                    Description = "Deska do paddleboardingu z pompką i wiosłem.",
                    Category = "Sporty wodne",
                    PricePerDay = 60,
                    TotalQuantity = 4,
                    ImageUrl = "/images/sup.jpg",
                    IsActive = true
                },
                new Equipment
                {
                    Id = 6,
                    Name = "Rakiety tenisowe (para)",
                    Description = "Dwie rakiety tenisowe + piłki, gotowe do gry.",
                    Category = "Sporty rakietowe",
                    PricePerDay = 20,
                    TotalQuantity = 12,
                    ImageUrl = "/images/tenis.jpg",
                    IsActive = true
                }
            );
        }
    }
}