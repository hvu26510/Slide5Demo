using System.ComponentModel.DataAnnotations;

namespace InputValidationDemo.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="ten san pham khong duoc trong")]
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
    }
}
