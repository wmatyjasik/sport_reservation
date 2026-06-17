using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportEquipmentRental.Models
{
    public class Equipment
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa jest wymagana")]
        [StringLength(100)]
        [Display(Name = "Nazwa sprzętu")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Opis")]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Kategoria")]
        public string Category { get; set; } = string.Empty;

        [Required]
        [Range(0, 10000)]
        [Display(Name = "Cena za dzień (PLN)")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PricePerDay { get; set; }

        [Required]
        [Range(0, 1000)]
        [Display(Name = "Liczba sztuk w wypożyczalni")]
        public int TotalQuantity { get; set; }

        [Display(Name = "Zdjęcie")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Dostępny")]
        public bool IsActive { get; set; } = true;

        // Relacja - rezerwacje dla tego sprzętu
        public List<Reservation> Reservations { get; set; } = new();
    }
}