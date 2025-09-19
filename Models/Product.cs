using System.Text.Json.Serialization;

namespace dzMVCitro.Models
{
    public class Product
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public double Price { get; set; }
        public string? Image { get; set; }
        public int Amount { get; set; }

        public int CatagoryId { get; set; }
        [JsonIgnore]
        public Catagory? Catagory { get; set; }
    }
}
