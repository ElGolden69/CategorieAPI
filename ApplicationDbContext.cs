
using Microsoft.EntityFrameworkCore;
using CategorieAPI.Models;

namespace CategorieAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Categorie> Categories { get; set; }
    }
}
