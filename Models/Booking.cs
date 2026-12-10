using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace GBC_Travel_Group_100.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public IdentityUser? User { get; set; }

        [Required]
        [Display(Name = "Service")]
        public BookingServiceType ServiceType { get; set; }

        public int? FlightId { get; set; }
        public Flight? Flight { get; set; }

        public int? HotelId { get; set; }
        public Hotel? Hotel { get; set; }

        public int? CarRentalId { get; set; }
        public CarRental? CarRental { get; set; }

        [Range(1, 100, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }

        [Range(1, 365, ErrorMessage = "Duration must be at least 1.")]
        public int? Duration { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Total")]
        public decimal TotalPrice { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Booked On")]
        public DateTime BookedOn { get; set; } = DateTime.UtcNow;
    }
}