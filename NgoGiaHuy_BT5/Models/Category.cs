using System.ComponentModel.DataAnnotations;

namespace NgoGiaHuy_BT5.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [StringLength(100, ErrorMessage = "Tên danh mục không được vượt quá 100 ký tự")]
        public string Name { get; set; }

        // Mối quan hệ một - nhiều với Product
        public List<Product>? Products { get; set; }
    }
}