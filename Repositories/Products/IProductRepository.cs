using dzMVCitro.Models;

namespace dzMVCitro.Repositories.Products
{
    public interface IProductRepository
    {
        IQueryable<Product> Products { get; }
        void Create(Product model);
        void Update(Product model);
        void Delete(Product model);
        Product? GetById(int id);
        IQueryable<Product> GetByCategory(Catagory catagory);
        IQueryable<Product> GetByPrice(int id);
        bool IsExists(string name);
        public IEnumerable<Catagory> GetAllCatagories();
    }
}
