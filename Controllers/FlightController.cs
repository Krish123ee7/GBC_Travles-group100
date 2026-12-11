using GBC_Travel_Group_100.Data;
using GBC_Travel_Group_100.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel_Group_100.Controllers
{
    public class FlightController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<FlightController> _logger;

        public FlightController(ApplicationDbContext context, ILogger<FlightController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var flights = await _context.Flights.AsNoTracking().ToListAsync();
            return View(flights);
        }

        [HttpGet]
        public async Task<IActionResult> Search(string? fromString, string? toString, DateTime? dateDate)
        {
            var flightQuery = _context.Flights.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(fromString))
            {
                flightQuery = flightQuery.Where(p => p.Origin.ToLower().Contains(fromString.Trim().ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(toString))
            {
                flightQuery = flightQuery.Where(p => p.Destination.ToLower().Contains(toString.Trim().ToLower()));
            }

            if (dateDate.HasValue)
            {
                var utcDate = DateTime.SpecifyKind(dateDate.Value.Date, DateTimeKind.Utc);
                var startDate = utcDate;
                var endDate = startDate.AddDays(1);

                flightQuery = flightQuery.Where(p => p.DepartureTime >= startDate && p.DepartureTime < endDate);
            }

            var flights = await flightQuery.ToListAsync();
            return View("Index", flights);
        }

        [HttpGet]
        public async Task<IActionResult> Filter(decimal? min, decimal? max, string? aircanada, string? westjet, string? porter, string? sortBy)
        {
            var flightQuery = _context.Flights.AsNoTracking().AsQueryable();

            if (min.HasValue)
            {
                flightQuery = flightQuery.Where(p => p.Price >= min.Value);
            }

            if (max.HasValue)
            {
                flightQuery = flightQuery.Where(p => p.Price <= max.Value);
            }

            var selectedAirlines = new List<string>();
            if (!string.IsNullOrEmpty(aircanada)) selectedAirlines.Add("Air Canada");
            if (!string.IsNullOrEmpty(westjet)) selectedAirlines.Add("WestJet");
            if (!string.IsNullOrEmpty(porter)) selectedAirlines.Add("Porter");

            if (selectedAirlines.Any())
            {
                flightQuery = flightQuery.Where(p => selectedAirlines.Contains(p.Airline));
            }

            var flights = await flightQuery.ToListAsync();
            return View("Index", flights);
        }

        public async Task<IActionResult> Sort(string? sortType)
        {
            var flightQuery = _context.Flights.AsNoTracking().AsQueryable();
            flightQuery = sortType == "LowToHigh"
                ? flightQuery.OrderBy(p => p.Price)
                : flightQuery.OrderByDescending(p => p.Price);

            var flights = await flightQuery.ToListAsync();
            return View("Index", flights);
        }

        [HttpGet("Flight/Details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var flight = await _context.Flights
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.FlightId == id);

            if (flight == null) return NotFound();

            return View(flight);
        }

        // --- Admin CRUD ---

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Manage()
        {
            var flights = await _context.Flights
                .AsNoTracking()
                .OrderBy(f => f.FlightId)
                .ToListAsync();

            return View(flights);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View("Form", new Flight());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Flight flight)
        {
            if (!ModelState.IsValid)
            {
                return View("Form", flight);
            }

            try
            {
                _context.Flights.Add(flight);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Admin created Flight {FlightId} ({FlightNumber})", flight.FlightId, flight.FlightNumber);
                TempData["SuccessMessage"] = $"Flight \"{flight.Airline} {flight.FlightNumber}\" was created.";
                return RedirectToAction(nameof(Manage));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating Flight {FlightNumber}", flight.FlightNumber);
                ModelState.AddModelError(string.Empty, "Unable to save flight right now. Please try again.");
                return View("Form", flight);
            }
        }

        [HttpGet("Flight/Edit/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var flight = await _context.Flights.FindAsync(id);
            if (flight == null) return NotFound();

            return View("Form", flight);
        }

        [HttpPost("Flight/Edit/{id:int}")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Flight flight)
        {
            if (id != flight.FlightId) return BadRequest();

            if (!ModelState.IsValid)
            {
                return View("Form", flight);
            }

            var existing = await _context.Flights.FindAsync(id);
            if (existing == null) return NotFound();

            try
            {
                existing.Airline = flight.Airline;
                existing.FlightNumber = flight.FlightNumber;
                existing.Origin = flight.Origin;
                existing.Destination = flight.Destination;
                existing.DepartureTime = flight.DepartureTime;
                existing.ArrivalTime = flight.ArrivalTime;
                existing.Price = flight.Price;
                existing.SeatsAvailable = flight.SeatsAvailable;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Admin updated Flight {FlightId} ({FlightNumber})", existing.FlightId, existing.FlightNumber);
                TempData["SuccessMessage"] = $"Flight \"{existing.Airline} {existing.FlightNumber}\" was updated.";
                return RedirectToAction(nameof(Manage));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating Flight {FlightId}", id);
                ModelState.AddModelError(string.Empty, "Unable to update flight right now. Please try again.");
                return View("Form", flight);
            }
        }

        [HttpGet("Flight/Delete/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var flight = await _context.Flights
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.FlightId == id);

            if (flight == null) return NotFound();

            return View(flight);
        }

        [HttpPost("Flight/Delete/{id:int}"), ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var flight = await _context.Flights.FindAsync(id);
            if (flight == null) return NotFound();

            bool hasBookings = await _context.Bookings.AnyAsync(b => b.FlightId == id);
            if (hasBookings)
            {
                TempData["ErrorMessage"] = $"Cannot delete flight \"{flight.Airline} {flight.FlightNumber}\" because existing bookings reference it.";
                return RedirectToAction(nameof(Manage));
            }

            try
            {
                _context.Flights.Remove(flight);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Admin deleted Flight {FlightId} ({FlightNumber})", flight.FlightId, flight.FlightNumber);
                TempData["SuccessMessage"] = $"Flight \"{flight.Airline} {flight.FlightNumber}\" was deleted.";
                return RedirectToAction(nameof(Manage));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting Flight {FlightId}", id);
                TempData["ErrorMessage"] = "Unable to delete flight right now. Please try again.";
                return RedirectToAction(nameof(Manage));
            }
        }
    }
}