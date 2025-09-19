using dzMVCitro.Models;

namespace dzMVCitro.Repositories.Catagories
{
    public class CatagoryRepository : ICatagoryRepository
    {
        private readonly AppDbContext _context;

        public CatagoryRepository(AppDbContext context)
        {

            _context = context;
        }

        public IQueryable<Catagory> Catagories => _context.Catagories;

        public void Create(Catagory model)
        {
            _context.Catagories.Add(model);
            _context.SaveChanges();
        }

        public void Delete(Catagory model)
        {
            _context.Catagories.Remove(model);
            _context.SaveChanges();
        }

        public Catagory? GetById(int id)
        {
            return _context.Catagories
                .FirstOrDefault(c => c.Id == id);
        }

        public Catagory? GetByName(string name)
        {
            return _context.Catagories
                .FirstOrDefault(c => c.Name.ToLower() == name.ToLower());
        }

        public bool IsExists(string name)
        {
            return _context.Catagories
               .Any(c => c.Name.ToLower() == name.ToLower());
        }

        public void Update(Catagory model)
        {
            _context.Catagories.Update(model);
            _context.SaveChanges();
        }
    }
}
