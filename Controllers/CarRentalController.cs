using GBC_Travel_Group_100.Data;
using GBC_Travel_Group_100.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel_Group_100.Controllers
{
    public class CarRentalController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CarRentalController> _logger;

        public CarRentalController(ApplicationDbContext context, ILogger<CarRentalController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /CarRental
        [HttpGet]
        public async Task<IActionResult> Index(string? pickupLocation, string? carType)
        {
            var query = _context.CarRentals.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(pickupLocation))
            {
                query = query.Where(c => EF.Functions.ILike(c.PickupLocation, $"%{pickupLocation.Trim()}%"));
            }

            if (!string.IsNullOrWhiteSpace(carType))
            {
                query = query.Where(c => EF.Functions.ILike(c.CarType, $"%{carType.Trim()}%"));
            }

            ViewData["PickupLocation"] = pickupLocation;
            ViewData["CarType"] = carType;

            var rentals = await query
                .OrderBy(c => c.PickupLocation)
                .ThenBy(c => c.PricePerDay)
                .ToListAsync();

            return View(rentals);
        }

        // GET: /CarRental/Details/5
        [HttpGet("CarRental/Details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var rental = await _context.CarRentals
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CarRentalId == id);

            if (rental == null)
            {
                return NotFound();
            }

            return View(rental);
        }

        // GET: /CarRental/Manage
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Manage()
        {
            var rentals = await _context.CarRentals
                .AsNoTracking()
                .OrderBy(c => c.CarRentalId)
                .ToListAsync();

            return View(rentals);
        }

        // GET: /CarRental/Create
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View("Form", new CarRental());
        }

        // POST: /CarRental/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CarRental carRental)
        {
            if (!ModelState.IsValid)
            {
                return View("Form", carRental);
            }

            _context.CarRentals.Add(carRental);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Admin created CarRental {CarRentalId} ({Company} {Model})",
                carRental.CarRentalId, carRental.Company, carRental.Model);

            TempData["SuccessMessage"] = $"Car rental \"{carRental.Company} {carRental.Model}\" was created.";
            return RedirectToAction(nameof(Manage));
        }

        // GET: /CarRental/Edit/5
        [HttpGet("CarRental/Edit/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var rental = await _context.CarRentals.FindAsync(id);
            if (rental == null)
            {
                return NotFound();
            }

            return View("Form", rental);
        }

        // POST: /CarRental/Edit/5
        [HttpPost("CarRental/Edit/{id:int}")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, CarRental carRental)
        {
            if (id != carRental.CarRentalId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View("Form", carRental);
            }

            var existing = await _context.CarRentals.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.Company = carRental.Company;
            existing.Model = carRental.Model;
            existing.CarType = carRental.CarType;
            existing.PickupLocation = carRental.PickupLocation;
            existing.PricePerDay = carRental.PricePerDay;
            existing.CarsAvailable = carRental.CarsAvailable;
            existing.ImageUrl = carRental.ImageUrl;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Admin updated CarRental {CarRentalId} ({Company} {Model})",
                existing.CarRentalId, existing.Company, existing.Model);

            TempData["SuccessMessage"] = $"Car rental \"{existing.Company} {existing.Model}\" was updated.";
            return RedirectToAction(nameof(Manage));
        }

        // GET: /CarRental/Delete/5
        [HttpGet("CarRental/Delete/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var rental = await _context.CarRentals
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CarRentalId == id);

            if (rental == null)
            {
                return NotFound();
            }

            return View(rental);
        }

        // POST: /CarRental/Delete/5
        [HttpPost("CarRental/Delete/{id:int}"), ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rental = await _context.CarRentals.FindAsync(id);
            if (rental == null)
            {
                return NotFound();
            }

            bool hasBookings = await _context.Bookings.AnyAsync(b => b.CarRentalId == id);
            if (hasBookings)
            {
                TempData["ErrorMessage"] = $"Cannot delete \"{rental.Company} {rental.Model}\" because existing bookings reference it.";
                return RedirectToAction(nameof(Manage));
            }

            _context.CarRentals.Remove(rental);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Admin deleted CarRental {CarRentalId} ({Company} {Model})",
                rental.CarRentalId, rental.Company, rental.Model);

            TempData["SuccessMessage"] = $"Car rental \"{rental.Company} {rental.Model}\" was deleted.";
            return RedirectToAction(nameof(Manage));
        }
    }
}