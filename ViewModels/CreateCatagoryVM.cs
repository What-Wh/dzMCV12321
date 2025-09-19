using System.ComponentModel.DataAnnotations;

namespace dzMVCitro.ViewModels
{
    public class CreateCatagoryVM
    {
        [Required(ErrorMessage = "Вкажіть назву категорії")]
        [MaxLength(50, ErrorMessage = "Максимальна довжина 50 символів")]
        public string? Name { get; set; }
    }
}
