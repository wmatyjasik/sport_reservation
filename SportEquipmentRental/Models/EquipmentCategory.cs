using System.ComponentModel.DataAnnotations;

namespace SportEquipmentRental.Models.ViewModels
{
    // Widok listy sprzętu z dostępnością
    public class EquipmentListViewModel
    {
        public List<Equipment> EquipmentList { get; set; } = new();
        public string? SearchTerm { get; set; }
        public string? SelectedCategory { get; set; }
        public List<string> Categories { get; set; } = new();
    }

    // Formularz tworzenia rezerwacji
    public class CreateReservationViewModel
    {
        public int EquipmentId { get; set; }
        public string EquipmentName { get; set; } = string.Empty;
        public decimal PricePerDay { get; set; }
        public int AvailableQuantity { get; set; }

        [Required(ErrorMessage = "Data początkowa jest wymagana")]
        [DataType(DataType.Date)]
        [Display(Name = "Data od")]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Data końcowa jest wymagana")]
        [DataType(DataType.Date)]
        [Display(Name = "Data do")]
        public DateTime EndDate { get; set; } = DateTime.Today.AddDays(1);

        [Required]
        [Range(1, 100, ErrorMessage = "Liczba sztuk musi być większa od 0")]
        [Display(Name = "Liczba sztuk")]
        public int Quantity { get; set; } = 1;
    }

    // Panel admina - dashboard
    public class AdminDashboardViewModel
    {
        public int TotalEquipment { get; set; }
        public int TotalReservations { get; set; }
        public int PendingReservations { get; set; }
        public int ActiveRentals { get; set; }
        public List<Reservation> RecentReservations { get; set; } = new();
    }
}