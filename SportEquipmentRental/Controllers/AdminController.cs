using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportEquipmentRental.Data;
using SportEquipmentRental.Models;
using SportEquipmentRental.Models.ViewModels;

namespace SportEquipmentRental.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AdminController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: /Admin  Dashboard
        public async Task<IActionResult> Index()
        {
            var vm = new AdminDashboardViewModel
            {
                TotalEquipment = await _context.Equipment.CountAsync(),
                TotalReservations = await _context.Reservations.CountAsync(),
                PendingReservations = await _context.Reservations.CountAsync(r => r.Status == ReservationStatus.Oczekująca),
                ActiveRentals = await _context.Reservations.CountAsync(r => r.Status == ReservationStatus.Wydana),
                RecentReservations = await _context.Reservations
                    .Include(r => r.Equipment)
                    .OrderByDescending(r => r.CreatedAt)
                    .Take(10)
                    .ToListAsync()
            };

            return View(vm);
        }

        // ZARZĄDZANIE SPRZĘTEM (CRUD)

        // GET: /Admin/Equipment
        public async Task<IActionResult> Equipment()
        {
            var list = await _context.Equipment.OrderBy(e => e.Name).ToListAsync();
            return View(list);
        }

        // GET: /Admin/CreateEquipment
        public IActionResult CreateEquipment()
        {
            return View(new Equipment());
        }

        // POST: /Admin/CreateEquipment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEquipment(Equipment model, IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (imageFile != null && imageFile.Length > 0)
            {
                model.ImageUrl = await SaveImage(imageFile);
            }

            _context.Equipment.Add(model);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Sprzęt został dodany.";
            return RedirectToAction(nameof(Equipment));
        }

        // GET: /Admin/EditEquipment/5
        public async Task<IActionResult> EditEquipment(int id)
        {
            var equipment = await _context.Equipment.FindAsync(id);
            if (equipment == null) return NotFound();

            return View(equipment);
        }

        // POST: /Admin/EditEquipment/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEquipment(int id, Equipment model, IFormFile? imageFile)
        {
            if (id != model.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var equipment = await _context.Equipment.FindAsync(id);
            if (equipment == null) return NotFound();

            equipment.Name = model.Name;
            equipment.Description = model.Description;
            equipment.Category = model.Category;
            equipment.PricePerDay = model.PricePerDay;
            equipment.TotalQuantity = model.TotalQuantity;
            equipment.IsActive = model.IsActive;

            if (imageFile != null && imageFile.Length > 0)
            {
                equipment.ImageUrl = await SaveImage(imageFile);
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Sprzęt został zaktualizowany.";
            return RedirectToAction(nameof(Equipment));
        }

        // POST: /Admin/DeleteEquipment/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteEquipment(int id)
        {
            var equipment = await _context.Equipment.FindAsync(id);
            if (equipment == null) return NotFound();

            // Jeśli sprzęt ma rezerwacje zostanie dezaktywowany
            bool hasReservations = await _context.Reservations.AnyAsync(r => r.EquipmentId == id);
            if (hasReservations)
            {
                equipment.IsActive = false;
                TempData["SuccessMessage"] = "Sprzęt posiada historię rezerwacji - został dezaktywowany (nie usunięty).";
            }
            else
            {
                _context.Equipment.Remove(equipment);
                TempData["SuccessMessage"] = "Sprzęt został usunięty.";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Equipment));
        }

        // ZARZĄDZANIE REZERWACJAMI

        // GET: /Admin/Reservations
        public async Task<IActionResult> Reservations(ReservationStatus? status)
        {
            var query = _context.Reservations
                .Include(r => r.Equipment)
                .OrderByDescending(r => r.CreatedAt)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(r => r.Status == status.Value);
            }

            var list = await query.ToListAsync();
            ViewBag.SelectedStatus = status;
            return View(list);
        }

        // POST: /Admin/UpdateReservationStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateReservationStatus(int id, ReservationStatus status)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null) return NotFound();

            reservation.Status = status;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Status rezerwacji został zmieniony.";
            return RedirectToAction(nameof(Reservations));
        }

        // Pomocnicza metoda do zapisu pliku obrazka
        private async Task<string> SaveImage(IFormFile file)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return "/images/uploads/" + uniqueFileName;
        }
    }
}