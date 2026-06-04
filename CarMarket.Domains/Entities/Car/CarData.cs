using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CarMarket.Domains.Entities.Refs;
using CarMarket.Domains.Enums;

namespace CarMarket.Domains.Entities.Car
{
    public class CarData : SharedFields
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        public CarCategory Category { get; set; }
        public CarBrand Brand { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public int Year { get; set; }
        public int Mileage { get; set; }

        [StringLength(50)]
        public string Color { get; set; } = string.Empty;

        public string? ImagePath1 { get; set; }
        public string? ImagePath2 { get; set; }
        public string? ImagePath3 { get; set; }

        public int UserId { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
