using GBC_Travel_Group_100.Data;
using GBC_Travel_Group_100.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel_Group_100.Controllers
{
    public class HotelController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HotelController> _logger;

        public HotelController(ApplicationDbContext context, ILogger<HotelController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var hotels = await _context.Hotels.AsNoTracking().ToListAsync();
            return View(hotels);
        }

        public async Task<IActionResult> Search(string? searchString)
        {
            var hotelsQuery = _context.Hotels.AsNoTracking().AsQueryable();

            bool searchPerformed = !string.IsNullOrWhiteSpace(searchString);

            if (searchPerformed)
            {
                var term = searchString!.Trim().ToLower();
                hotelsQuery = hotelsQuery.Where(p =>
                    p.Name.ToLower().Contains(term) ||
                    (p.Description != null && p.Description.ToLower().Contains(term)));
            }

            var hotels = await hotelsQuery.ToListAsync();

            ViewData["SearchPerformed"] = searchPerformed;
            ViewData["SearchString"] = searchString;

            return View("Index", hotels);
        }

        [HttpGet("Hotel/Details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var hotel = await _context.Hotels
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.HotelId == id);

            if (hotel == null) return NotFound();

            return View(hotel);
        }

        // --- Admin CRUD ---

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Manage()
        {
            var hotels = await _context.Hotels
                .AsNoTracking()
                .OrderBy(h => h.HotelId)
                .ToListAsync();

            return View(hotels);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View("Form", new Hotel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Hotel hotel)
        {
            if (!ModelState.IsValid)
            {
                return View("Form", hotel);
            }

            try
            {
                _context.Hotels.Add(hotel);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Admin created Hotel {HotelId} ({Name})", hotel.HotelId, hotel.Name);
                TempData["SuccessMessage"] = $"Hotel \"{hotel.Name}\" was created.";
                return RedirectToAction(nameof(Manage));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating Hotel {Name}", hotel.Name);
                ModelState.AddModelError(string.Empty, "Unable to save hotel right now. Please try again.");
                return View("Form", hotel);
            }
        }

        [HttpGet("Hotel/Edit/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var hotel = await _context.Hotels.FindAsync(id);
            if (hotel == null) return NotFound();

            return View("Form", hotel);
        }

        [HttpPost("Hotel/Edit/{id:int}")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Hotel hotel)
        {
            if (id != hotel.HotelId) return BadRequest();

            if (!ModelState.IsValid)
            {
                return View("Form", hotel);
            }

            var existing = await _context.Hotels.FindAsync(id);
            if (existing == null) return NotFound();

            try
            {
                existing.Name = hotel.Name;
                existing.Description = hotel.Description;
                existing.PricePerNight = hotel.PricePerNight;
                existing.RoomsAvailable = hotel.RoomsAvailable;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Admin updated Hotel {HotelId} ({Name})", existing.HotelId, existing.Name);
                TempData["SuccessMessage"] = $"Hotel \"{existing.Name}\" was updated.";
                return RedirectToAction(nameof(Manage));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating Hotel {HotelId}", id);
                ModelState.AddModelError(string.Empty, "Unable to update hotel right now. Please try again.");
                return View("Form", hotel);
            }
        }

        [HttpGet("Hotel/Delete/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var hotel = await _context.Hotels
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.HotelId == id);

            if (hotel == null) return NotFound();

            return View(hotel);
        }

        [HttpPost("Hotel/Delete/{id:int}"), ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hotel = await _context.Hotels.FindAsync(id);
            if (hotel == null) return NotFound();

            bool hasBookings = await _context.Bookings.AnyAsync(b => b.HotelId == id);
            if (hasBookings)
            {
                TempData["ErrorMessage"] = $"Cannot delete hotel \"{hotel.Name}\" because existing bookings reference it.";
                return RedirectToAction(nameof(Manage));
            }

            try
            {
                _context.Hotels.Remove(hotel);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Admin deleted Hotel {HotelId} ({Name})", hotel.HotelId, hotel.Name);
                TempData["SuccessMessage"] = $"Hotel \"{hotel.Name}\" was deleted.";
                return RedirectToAction(nameof(Manage));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting Hotel {HotelId}", id);
                TempData["ErrorMessage"] = "Unable to delete hotel right now. Please try again.";
                return RedirectToAction(nameof(Manage));
            }
        }
    }
}