using System.ComponentModel.DataAnnotations;
using CarMarket.Domains.Enums;

namespace CarMarket.Domains.Models.Car
{
    public class CarDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public CarCategory Category { get; set; }

        [Required]
        public CarBrand Brand { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int Year { get; set; }

        public int Mileage { get; set; }

        [StringLength(50)]
        public string Color { get; set; } = string.Empty;

        public string? ImagePath1 { get; set; }
        public string? ImagePath2 { get; set; }
        public string? ImagePath3 { get; set; }

        public int UserId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
