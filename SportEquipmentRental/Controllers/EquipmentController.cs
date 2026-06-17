using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportEquipmentRental.Data;
using SportEquipmentRental.Models;
using SportEquipmentRental.Models.ViewModels;

namespace SportEquipmentRental.Controllers
{
    public class EquipmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EquipmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Equipment lub /Equipment/Index
        public async Task<IActionResult> Index(string? search, string? category)
        {
            var query = _context.Equipment.Where(e => e.IsActive);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e => e.Name.Contains(search) || (e.Description != null && e.Description.Contains(search)));
            }

            if (!string.IsNullOrWhiteSpace(category) && category != "Wszystkie")
            {
                query = query.Where(e => e.Category == category);
            }

            var equipmentList = await query.ToListAsync();

            var categories = await _context.Equipment
                .Where(e => e.IsActive)
                .Select(e => e.Category)
                .Distinct()
                .ToListAsync();

            var vm = new EquipmentListViewModel
            {
                EquipmentList = equipmentList,
                SearchTerm = search,
                SelectedCategory = category,
                Categories = categories
            };

            return View(vm);
        }

        // GET: /Equipment/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var equipment = await _context.Equipment
                .FirstOrDefaultAsync(e => e.Id == id && e.IsActive);

            if (equipment == null)
            {
                return NotFound();
            }

            return View(equipment);
        }
    }
}