
using CategorieAPI.Models;
using CategorieAPI.Repositories;

namespace CategorieAPI.Services
{
    public class CategorieService : ICategorieService
    {
        private readonly ICategorieRepository _repository;

        public CategorieService(ICategorieRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Categorie> GetAll()
        {
            return _repository.GetAll();
        }

        public Categorie? GetById(int id)
        {
            return _repository.GetById(id);
        }

        public void Add(Categorie categorie)
        {
            _repository.Add(categorie);
        }

        public bool Update(int id, Categorie categorie)
        {
            var existingCategorie = _repository.GetById(id);

            if (existingCategorie == null)
            {
                return false;
            }

            existingCategorie.Nom = categorie.Nom;

            _repository.Update(existingCategorie);

            return true;
        }

        public bool Delete(int id)
        {
            var categorie = _repository.GetById(id);

            if (categorie == null)
            {
                return false;
            }

            _repository.Delete(categorie);

            return true;
        }
    }
}
