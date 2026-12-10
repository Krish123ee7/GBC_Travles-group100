using System.Runtime.InteropServices.JavaScript;
using GBC_Travel_Group_100.Data;
using GBC_Travel_Group_100.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel_Group_100.Controllers
{
    public class FlightController : Controller
    {
        private readonly ApplicationDbContext _context;
        public FlightController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var flight = _context.Flights.ToList(); 
            return View(flight); // need this 
        }

        [HttpGet]
        public async Task<IActionResult> Search(string fromString, string toString, DateTime? dateDate)
        {
            var flightQuery = _context.Flights.AsQueryable();

            if (!string.IsNullOrEmpty(fromString))
            {
                flightQuery = flightQuery.Where(p => p.Origin.ToLower().Contains(fromString.ToLower()));
            }

            if (!string.IsNullOrEmpty(toString))
            {
                flightQuery = flightQuery.Where(p => p.Destination.ToLower().Contains(toString.ToLower()));
            }

            // PostgreSQL-friendly date range check with UTC Kind enforcement
            if (dateDate.HasValue)
            {
                var utcDate = DateTime.SpecifyKind(dateDate.Value.Date, DateTimeKind.Utc);
                var startDate = utcDate;
                var endDate = startDate.AddDays(1);
                
                flightQuery = flightQuery.Where(p => p.DepartureTime >= startDate && p.DepartureTime < endDate);
            }

            var flights = await flightQuery.ToListAsync();
            
            return View("index", flights);
        }

        [HttpGet]
        public async Task<IActionResult> Filter(decimal? min, decimal? max, string? aircanada, string? westjet, string? porter, string? sortBy)
        {
            var flightQuery = _context.Flights.AsQueryable();
            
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

            var flight = await flightQuery.ToListAsync();
            
            return View("Index", flight);
        }

        public async Task<IActionResult> Sort(string? sortType)
        {
            var flightQuery = _context.Flights.AsQueryable(); 
            if (sortType == "LowToHigh")
            {
                flightQuery = flightQuery.OrderBy(p => p.Price);
            
            }
            else
            {
                flightQuery = flightQuery.OrderByDescending(p => p.Price);
              
            }
            var flights = await flightQuery.ToListAsync();
            return View("Index", flights);
        }
        
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var flight = await _context.Flights
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.FlightId == id);

            if (flight == null) return NotFound();

            return View(flight);
        }
    }
}