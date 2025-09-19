using dzMVCitro.Models;

namespace dzMVCitro.ViewModels
{
    public class CreateProductVM
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public double Price { get; set; }
        public int Amount { get; set; }
        public int CatagoryId { get; set; }
        public IFormFile? Image { get; set; }
        public IEnumerable<Catagory> Catagories { get; set; } = [];
    }
}
