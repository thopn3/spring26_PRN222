using System.ComponentModel.DataAnnotations;

namespace Module2_ASP_NET_CoreEmpty_CodeFirst.Models
{
    public class User
    {
        [Display(Name="ID")]
        public int Id { get; set; }
        // Attribute nhằm kiểm soát tính hợp lệ dữ liệu trước khi cung cấp cho DB
        [Display(Name="Username")]
        [Required(AllowEmptyStrings =false, ErrorMessage ="Name is required")]
        [StringLength(maximumLength:20, MinimumLength =5, ErrorMessage ="Length must be between 5 to 20")]
        public string Name { get; set; }
    }
}
