using dzMVCitro.Models;
using System.ComponentModel.DataAnnotations;

namespace dzMVCitro.ViewModels
{
    public class UpdateProductVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Вкажіть назву продукта")]
        [MaxLength(50, ErrorMessage = "Максимальна довжина 50 символів")]
        public string? Name { get; set; }
        [MaxLength(500, ErrorMessage = "Максимальна довжина 500 символів")]
        public string? Description { get; set; }
        [Required(ErrorMessage = "Вкажіть ціну продукта")]
        public double Price { get; set; }
        public int Amount { get; set; }
        public string? Image { get; set; }
        public int CatagoryId { get; set; }
        public IEnumerable<Catagory> Catagories { get; set; } = [];
    }
}
