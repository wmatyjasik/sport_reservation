using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportEquipmentRental.Models
{
    public enum ReservationStatus
    {
        Oczekująca = 0,
        Potwierdzona = 1,
        Wydana = 2,
        Zwrócona = 3,
        Anulowana = 4
    }

    public class Reservation
    {
        public int Id { get; set; }

        [Required]
        public int EquipmentId { get; set; }

        [ForeignKey("EquipmentId")]
        public Equipment? Equipment { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Data początkowa jest wymagana")]
        [Display(Name = "Data od")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Data końcowa jest wymagana")]
        [Display(Name = "Data do")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required]
        [Range(1, 100)]
        [Display(Name = "Liczba sztuk")]
        public int Quantity { get; set; } = 1;

        [Display(Name = "Status")]
        public ReservationStatus Status { get; set; } = ReservationStatus.Oczekująca;

        [Display(Name = "Data utworzenia")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Koszt całkowity")]
        public decimal TotalCost { get; set; }

        [NotMapped]
        [Display(Name = "Liczba dni")]
        public int NumberOfDays => (EndDate - StartDate).Days + 1;
    }
}