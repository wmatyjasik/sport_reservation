using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportEquipmentRental.Data;
using SportEquipmentRental.Models;
using SportEquipmentRental.Models.ViewModels;
using System.Security.Claims;

namespace SportEquipmentRental.Controllers
{
    [Authorize] // wymaga zalogowania do wszystkich akcji w tym kontrolerze
    public class ReservationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReservationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Reservation/Create/5  (5 = EquipmentId)
        public async Task<IActionResult> Create(int id)
        {
            var equipment = await _context.Equipment.FindAsync(id);
            if (equipment == null || !equipment.IsActive)
            {
                return NotFound();
            }

            var vm = new CreateReservationViewModel
            {
                EquipmentId = equipment.Id,
                EquipmentName = equipment.Name,
                PricePerDay = equipment.PricePerDay,
                AvailableQuantity = equipment.TotalQuantity,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(1),
                Quantity = 1
            };

            return View(vm);
        }

        // POST: /Reservation/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateReservationViewModel vm)
        {
            var equipment = await _context.Equipment.FindAsync(vm.EquipmentId);
            if (equipment == null || !equipment.IsActive)
            {
                return NotFound();
            }

            // Walidacja dat
            if (vm.EndDate < vm.StartDate)
            {
                ModelState.AddModelError("EndDate", "Data zakończenia musi być po dacie początkowej.");
            }

            if (vm.StartDate < DateTime.Today)
            {
                ModelState.AddModelError("StartDate", "Data początkowa nie może być z przeszłości.");
            }

            if (!ModelState.IsValid)
            {
                vm.EquipmentName = equipment.Name;
                vm.PricePerDay = equipment.PricePerDay;
                vm.AvailableQuantity = equipment.TotalQuantity;
                return View(vm);
            }

            // Sprawdzenie dostępności sprzętu w danym terminie
            int reservedQuantity = await GetReservedQuantity(vm.EquipmentId, vm.StartDate, vm.EndDate);
            int availableNow = equipment.TotalQuantity - reservedQuantity;

            if (vm.Quantity > availableNow)
            {
                ModelState.AddModelError("Quantity",
                    $"Niewystarczająca dostępność. W wybranym terminie dostępne jest tylko {availableNow} szt.");

                vm.EquipmentName = equipment.Name;
                vm.PricePerDay = equipment.PricePerDay;
                vm.AvailableQuantity = availableNow;
                return View(vm);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            int days = (vm.EndDate - vm.StartDate).Days + 1;
            var reservation = new Reservation
            {
                EquipmentId = vm.EquipmentId,
                UserId = userId,
                StartDate = vm.StartDate,
                EndDate = vm.EndDate,
                Quantity = vm.Quantity,
                Status = ReservationStatus.Oczekująca,
                CreatedAt = DateTime.Now,
                TotalCost = days * vm.Quantity * equipment.PricePerDay
            };

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Rezerwacja została złożona! Czeka na potwierdzenie przez administratora.";
            return RedirectToAction("MyReservations");
        }

        // GET: /Reservation/MyReservations
        public async Task<IActionResult> MyReservations()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var reservations = await _context.Reservations
                .Include(r => r.Equipment)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(reservations);
        }

        // POST: /Reservation/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var reservation = await _context.Reservations
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

            if (reservation == null)
            {
                return NotFound();
            }

            // Można anulować tylko rezerwacje, które nie są jeszcze wydane/zwrócone
            if (reservation.Status == ReservationStatus.Oczekująca || reservation.Status == ReservationStatus.Potwierdzona)
            {
                reservation.Status = ReservationStatus.Anulowana;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Rezerwacja została anulowana.";
            }
            else
            {
                TempData["ErrorMessage"] = "Nie można anulować tej rezerwacji.";
            }

            return RedirectToAction("MyReservations");
        }

        // Pomocnicza metoda - oblicza ile sztuk danego sprzętu jest już zarezerwowane
        // w terminie nakładającym się z podanym zakresem dat.
        // Status Anulowana nie blokuje dostępności.
        private async Task<int> GetReservedQuantity(int equipmentId, DateTime startDate, DateTime endDate)
        {
            var overlapping = await _context.Reservations
                .Where(r => r.EquipmentId == equipmentId
                            && r.Status != ReservationStatus.Anulowana
                            && r.StartDate <= endDate
                            && r.EndDate >= startDate)
                .ToListAsync();

            return overlapping.Sum(r => r.Quantity);
        }
    }
}