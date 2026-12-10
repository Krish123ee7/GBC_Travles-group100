using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GBC_Travel_Group_100.Models
{
    public class Hotel
    {
        [Key]
        public int HotelId { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Location { get; set; } = string.Empty;

        [StringLength(150)]
        public string? Address { get; set; }

        [Range(1, 5)]
        [Display(Name = "Star Rating")]
        public int StarRating { get; set; }

        [Range(0.01, 100000)]
        [Column(TypeName = "decimal(10,2)")]
        [DataType(DataType.Currency)]
        [Display(Name = "Price per Night")]
        public decimal PricePerNight { get; set; }

        [Range(0, 1000)]
        [Display(Name = "Rooms Available")]
        public int RoomsAvailable { get; set; }

        [StringLength(300)]
        public string? Amenities { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [StringLength(300)]
        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }
    }
}