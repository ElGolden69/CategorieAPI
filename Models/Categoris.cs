
using System.ComponentModel.DataAnnotations;

namespace CategorieAPI.Models
{
    public class Categorie
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
