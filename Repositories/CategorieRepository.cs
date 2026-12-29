
using CategorieAPI.Data;
using CategorieAPI.Models;

namespace CategorieAPI.Repositories
{
    public class CategorieRepository : ICategorieRepository
    {
        private readonly ApplicationDbContext _context;

        public CategorieRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Categorie> GetAll()
        {
            return _context.Categories.ToList();
        }

        public Categorie? GetById(int id)
        {
            return _context.Categories.Find(id);
        }

        public void Add(Categorie categorie)
        {
            _context.Categories.Add(categorie);
            _context.SaveChanges();
        }

        public void Update(Categorie categorie)
        {
            _context.Categories.Update(categorie);
            _context.SaveChanges();
        }

        public void Delete(Categorie categorie)
        {
            _context.Categories.Remove(categorie);
            _context.SaveChanges();
        }
    }
}
