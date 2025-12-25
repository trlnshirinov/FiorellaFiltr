using System.ComponentModel.DataAnnotations;

namespace Fiorello.Models
{
    public class Product : BaseEntity
    {
        [Required]
        [MaxLength(60)]
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; } 
        public ICollection<ProductImage> ProductImages { get; set; }
    }
}
