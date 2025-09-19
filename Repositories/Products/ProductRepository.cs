using dzMVCitro.Models;
using Microsoft.EntityFrameworkCore;

namespace dzMVCitro.Repositories.Products
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        public IQueryable<Product> Products => _context.Products.Include(p => p.Catagory);

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }
        public IEnumerable<Catagory> GetAllCatagories()
        {
            return _context.Catagories;
        }
        public void Create(Product model)
        {
            _context.Products.Add(model);
            _context.SaveChanges();
        }

        public void Delete(Product model)
        {
            _context.Products.Remove(model);
            _context.SaveChanges();
        }

        public IQueryable<Product> GetByCategory(Catagory catagory)
        {
            return _context.Products.Where(p => p.Catagory ==  catagory);
        }

        public Product? GetById(int id)
        {
            return _context.Products.FirstOrDefault(p => p.Id == id);
        }

        public IQueryable<Product> GetByPrice(int price)
        {
            return _context.Products.Where(p => p.Price == price);
        }

        public bool IsExists(string name)
        {
            return _context.Products.Any(p => p.Name.ToLower() == name.ToLower());
        }

        public void Update(Product model)
        {
            _context.Products.Update(model);
            _context.SaveChanges();
        }
    }
}
