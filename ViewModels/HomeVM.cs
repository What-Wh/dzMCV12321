using dzMVCitro.Models;

namespace dzMVCitro.ViewModels
{
    public class HomeVM
    {
        public IEnumerable<Product> Products { get; set; } = [];
        public IEnumerable<Catagory> Categories { get; set; } = [];
    }
}
