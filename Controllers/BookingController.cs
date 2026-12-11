using GBC_Travel_Group_100.Data;
using GBC_Travel_Group_100.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel_Group_100.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ILogger<BookingController> _logger;

        public BookingController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            ILogger<BookingController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: /Booking/Create?flightId=1 | hotelId=1 | carRentalId=1
        [HttpGet]
        public async Task<IActionResult> Create(int? flightId, int? hotelId, int? carRentalId)
        {
            var booking = new Booking
            {
                Quantity = 1,
                StartDate = DateTime.Today.AddDays(1),
                Duration = 1
            };

            if (flightId.HasValue)
            {
                var flight = await _context.Flights.AsNoTracking()
                    .FirstOrDefaultAsync(f => f.FlightId == flightId.Value);
                if (flight == null) return NotFound();

                booking.ServiceType = BookingServiceType.Flight;
                booking.FlightId = flight.FlightId;
                booking.Duration = null;

                ViewData["UnitPrice"] = flight.Price;
                ViewData["AvailableCount"] = flight.SeatsAvailable;
                ViewData["ListingTitle"] = $"{flight.Airline} ({flight.FlightNumber})";
                return View(booking);
            }

            if (hotelId.HasValue)
            {
                var hotel = await _context.Hotels.AsNoTracking()
                    .FirstOrDefaultAsync(h => h.HotelId == hotelId.Value);
                if (hotel == null) return NotFound();

                booking.ServiceType = BookingServiceType.Hotel;
                booking.HotelId = hotel.HotelId;
                booking.Duration = 1;

                ViewData["UnitPrice"] = hotel.PricePerNight;
                ViewData["AvailableCount"] = hotel.RoomsAvailable;
                ViewData["ListingTitle"] = hotel.Name;
                return View(booking);
            }

            if (carRentalId.HasValue)
            {
                var rental = await _context.CarRentals.AsNoTracking()
                    .FirstOrDefaultAsync(c => c.CarRentalId == carRentalId.Value);
                if (rental == null) return NotFound();

                booking.ServiceType = BookingServiceType.CarRental;
                booking.CarRentalId = rental.CarRentalId;
                booking.Duration = 1;

                ViewData["UnitPrice"] = rental.PricePerDay;
                ViewData["AvailableCount"] = rental.CarsAvailable;
                ViewData["ListingTitle"] = $"{rental.Company} {rental.Model}";
                return View(booking);
            }

            return BadRequest("A valid flight, hotel, or car rental must be selected.");
        }

        // POST: /Booking/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking booking)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            booking.UserId = userId;
            ModelState.Remove(nameof(booking.UserId));

            if (booking.StartDate.HasValue && booking.StartDate.Value.Date < DateTime.Today)
            {
                ModelState.AddModelError(nameof(booking.StartDate), "Start date cannot be in the past.");
            }

            if (booking.ServiceType != BookingServiceType.Flight && (!booking.Duration.HasValue || booking.Duration.Value < 1))
            {
                ModelState.AddModelError(nameof(booking.Duration), "Duration must be at least 1.");
            }

            decimal unitPrice = 0m;
            int availableCount = 0;
            string listingTitle = "Selected Service";
            string summaryDetail = string.Empty;

            Flight? flight = null;
            Hotel? hotel = null;
            CarRental? carRental = null;

            switch (booking.ServiceType)
            {
                case BookingServiceType.Flight:
                    if (!booking.FlightId.HasValue)
                    {
                        ModelState.AddModelError(string.Empty, "Flight selection is missing.");
                        break;
                    }
                    flight = await _context.Flights.FirstOrDefaultAsync(f => f.FlightId == booking.FlightId.Value);
                    if (flight == null) return NotFound();

                    unitPrice = flight.Price;
                    availableCount = flight.SeatsAvailable;
                    listingTitle = $"{flight.Airline} ({flight.FlightNumber})";
                    summaryDetail = $"{booking.Quantity} passenger(s)";
                    booking.Duration = null;
                    break;

                case BookingServiceType.Hotel:
                    if (!booking.HotelId.HasValue)
                    {
                        ModelState.AddModelError(string.Empty, "Hotel selection is missing.");
                        break;
                    }
                    hotel = await _context.Hotels.FirstOrDefaultAsync(h => h.HotelId == booking.HotelId.Value);
                    if (hotel == null) return NotFound();

                    unitPrice = hotel.PricePerNight;
                    availableCount = hotel.RoomsAvailable;
                    listingTitle = hotel.Name;
                    summaryDetail = $"{booking.Duration ?? 1} night(s), {booking.Quantity} room(s)";
                    break;

                case BookingServiceType.CarRental:
                    if (!booking.CarRentalId.HasValue)
                    {
                        ModelState.AddModelError(string.Empty, "Car rental selection is missing.");
                        break;
                    }
                    carRental = await _context.CarRentals.FirstOrDefaultAsync(c => c.CarRentalId == booking.CarRentalId.Value);
                    if (carRental == null) return NotFound();

                    unitPrice = carRental.PricePerDay;
                    availableCount = carRental.CarsAvailable;
                    listingTitle = $"{carRental.Company} {carRental.Model}";
                    summaryDetail = $"{booking.Duration ?? 1} day(s), {booking.Quantity} car(s)";
                    break;

                default:
                    ModelState.AddModelError(nameof(booking.ServiceType), "Invalid service type.");
                    break;
            }

            if (ModelState.IsValid && booking.Quantity > availableCount)
            {
                ModelState.AddModelError(nameof(booking.Quantity),
                    $"Only {availableCount} available for {listingTitle}.");
            }

            if (!ModelState.IsValid)
            {
                ViewData["UnitPrice"] = unitPrice;
                ViewData["AvailableCount"] = availableCount;
                ViewData["ListingTitle"] = listingTitle;
                return View(booking);
            }

            try
            {
                if (booking.ServiceType == BookingServiceType.Flight && flight != null)
                {
                    flight.SeatsAvailable -= booking.Quantity;
                    booking.TotalPrice = unitPrice * booking.Quantity;
                }
                else if (booking.ServiceType == BookingServiceType.Hotel && hotel != null)
                {
                    hotel.RoomsAvailable -= booking.Quantity;
                    booking.TotalPrice = unitPrice * booking.Quantity * (booking.Duration ?? 1);
                }
                else if (booking.ServiceType == BookingServiceType.CarRental && carRental != null)
                {
                    carRental.CarsAvailable -= booking.Quantity;
                    booking.TotalPrice = unitPrice * booking.Quantity * (booking.Duration ?? 1);
                }

                if (booking.StartDate.HasValue)
                {
                    booking.StartDate = DateTime.SpecifyKind(booking.StartDate.Value.Date, DateTimeKind.Utc);
                }

                booking.UserId = userId;
                booking.BookedOn = DateTime.UtcNow;

                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Created Booking #{BookingId} for User {UserId} ({ServiceType}, Total: {TotalPrice:C})",
                    booking.BookingId, userId, booking.ServiceType, booking.TotalPrice);

                TempData["SuccessMessage"] =
                    $"Booking #{booking.BookingId} confirmed — {listingTitle}, {summaryDetail}. Total {booking.TotalPrice:C}.";
                return RedirectToAction(nameof(MyBookings));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Failed to save booking for User {UserId} and ServiceType {ServiceType}",
                    userId, booking.ServiceType);

                var detail = ex.InnerException?.Message ?? ex.Message;
                ModelState.AddModelError(string.Empty,
                    $"We could not complete your booking due to a system error: {detail}");
                ViewData["UnitPrice"] = unitPrice;
                ViewData["AvailableCount"] = availableCount;
                ViewData["ListingTitle"] = listingTitle;
                return View(booking);
            }
        }

        // GET: /Booking/MyBookings
        [HttpGet]
        public async Task<IActionResult> MyBookings()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var bookings = await _context.Bookings
                .AsNoTracking()
                .Include(b => b.Flight)
                .Include(b => b.Hotel)
                .Include(b => b.CarRental)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookedOn)
                .ToListAsync();

            return View(bookings);
        }
    }
}