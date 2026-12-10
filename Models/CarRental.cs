using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GBC_Travel_Group_100.Models
{
    public class CarRental
    {
        [Key]
        public int CarRentalId { get; set; }

        [Required(ErrorMessage = "Rental company is required.")]
        [StringLength(60)]
        public string Company { get; set; } = string.Empty;

        [Required(ErrorMessage = "Car model is required.")]
        [StringLength(80)]
        public string Model { get; set; } = string.Empty;

        [Required(ErrorMessage = "Car type is required.")]
        [StringLength(40)]
        [Display(Name = "Car Type")]
        public string CarType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pickup location is required.")]
        [StringLength(80)]
        [Display(Name = "Pickup Location")]
        public string PickupLocation { get; set; } = string.Empty;

        [Range(0.01, 10000, ErrorMessage = "Price per day must be greater than zero.")]
        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Price Per Day")]
        public decimal PricePerDay { get; set; }

        [Range(0, 500, ErrorMessage = "Cars available must be 0 or more.")]
        [Display(Name = "Cars Available")]
        public int CarsAvailable { get; set; }

        [StringLength(300)]
        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}