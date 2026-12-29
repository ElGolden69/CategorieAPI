using CategorieAPI.Models;

namespace CategorieAPI.Repositories
{
    public interface ICategorieService
    {
        IEnumerable<Categorie> GetAll();
        Categorie? GetById(int id);
        void Add(Categorie categorie);
        bool Update(int id, Categorie categorie);
        bool Delete(int id);
    }
}
