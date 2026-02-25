using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Module2_ASP_NET_CoreEmpty_CodeFirst.Models
{
    public class Product
    {
        [Display(Name = "Product Id")]
        [Required(ErrorMessage = "Product Id is required")]
        [Key]
        public int Id { get; set; }
        [Display(Name = "Product Name")]
        [Required(ErrorMessage = "Product Name is required")]
        [StringLength(maximumLength:50, MinimumLength = 5, ErrorMessage = "String length must be 5 - 50 characters!")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Price is required")]
        [Range(minimum:0, maximum:9999, ErrorMessage = "Must be range [0 - 9999]")]
        public int? Price { get; set; } = 0;
        public int? Quantity { get; set; } = 0;
        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        [JsonIgnore]
        public Category? Category { get; set; }
    }
}
