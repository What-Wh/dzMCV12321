using dzMVCitro.Models;

namespace dzMVCitro.Repositories.Catagories
{
    public interface ICatagoryRepository
    {
        IQueryable<Catagory> Catagories { get; }
        void Create(Catagory model);
        void Update(Catagory model);
        void Delete(Catagory model);
        Catagory? GetById(int id);
        Catagory? GetByName(string name);
        bool IsExists(string name);
    }
}
