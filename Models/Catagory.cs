namespace dzMVCitro.Models
{
    public class Catagory
    {
        public int Id { get; set; }
        public required string Name { get; set; }

        public ICollection<Product> Products { get; set; } = [];
    }
}
