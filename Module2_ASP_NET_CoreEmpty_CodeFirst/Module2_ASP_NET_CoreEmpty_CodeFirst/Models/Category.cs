using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Module2_ASP_NET_CoreEmpty_CodeFirst.Models
{
    public class Category
    {
        [Display(Name ="Category Id")]
        [Required(ErrorMessage = "Category Id is required")]
        [Key]
        public int Id { get; set; }
        [Display(Name = "Category Name")]
        [Required(ErrorMessage = "Category name is required")]
        public string Name { get; set; }
        [JsonIgnore]
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
