using GBC_Travel_Group_100.Data;
using GBC_Travel_Group_100.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel_Group_100.Controllers
{
    public class HotelController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HotelController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var hotels = _context.Hotels.ToList();
            return View(hotels);
            //return RedirectToAction(nameof(Search));
        }
        public async Task<IActionResult> Search(String searchString)
        {
            
            var hotelsQuery = _context.Hotels.AsQueryable();
            
            bool searchPerformed = !string.IsNullOrWhiteSpace(searchString);
            
            if (searchPerformed)
            {
                searchString = searchString.ToLower();

                
                hotelsQuery = hotelsQuery.Where(p =>
                    p.Name.ToLower().Contains(searchString) ||
                    (p.Description != null && p.Description.ToLower().Contains(searchString)));
            }
            
            var hotels = await hotelsQuery.ToListAsync();
            
            ViewData["SearchPerformed"] = searchPerformed;
            ViewData["SearchString"] = searchString;
            
            return View("Index", hotels);
            

        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var hotel = await _context.Hotels
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.HotelId == id);

            if (hotel == null) return NotFound();

            return View(hotel);
        }
        
    }
}