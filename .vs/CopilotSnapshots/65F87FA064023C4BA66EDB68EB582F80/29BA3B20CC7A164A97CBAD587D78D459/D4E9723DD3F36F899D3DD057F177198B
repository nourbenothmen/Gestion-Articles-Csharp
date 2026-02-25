using System.ComponentModel.DataAnnotations;

namespace GestionArticles.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 5)]
        public required string Name { get; set; }
        [Required]
        [Display(Name = "Prix en dinar :")]
        public float Price { get; set; }
        [Required]
        [Display(Name = "Quantité en unité :")]
        public int QteStock { get; set; }
        public int CategoryId { get; set; }
        public required Category Category { get; set; }

        [Required]
        [Display(Name = "Image :")]
        public required string Image { get; set; }
    }
}
