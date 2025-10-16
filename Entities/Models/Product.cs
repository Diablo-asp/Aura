using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        [MinLength(3)]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool Status { get; set; }
        public string MainImg { get; set; } = string.Empty;
        [Range(0, 1_000_000)]
        public decimal Price { get; set; }
        [Range(0, 50000)]
        public int Quantity { get; set; }
        [Range(0, 5)]
        public double Rate { get; set; }
        [Range(0, 100)]

        public double Discount { get; set; }
        public int Traffic { get; set; }
        public int CategoryId { get; set; }
        [ForeignKey(nameof(CategoryId))]
        public Categories Categories { get; set; } = null!;
    }
}
