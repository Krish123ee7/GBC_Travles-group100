using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GBC_Travel_Group_100.Models
{
    public class Flight
    {
        [Key]
        public int FlightId { get; set; }

        [Required, StringLength(60)]
        [Display(Name = "Airline")]
        public string Airline { get; set; } = string.Empty;

        [Required, StringLength(10)]
        [Display(Name = "Flight #")]
        public string FlightNumber { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Origin { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Destination { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Departure")]
        public DateTime DepartureTime { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Arrival")]
        public DateTime ArrivalTime { get; set; }

        [Range(0, 5)]
        public int Stops { get; set; }

        [Range(0.01, 100000)]
        [Column(TypeName = "decimal(10,2)")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [Range(0, 1000)]
        [Display(Name = "Seats Available")]
        public int SeatsAvailable { get; set; }

        [StringLength(300)]
        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }
    }
}