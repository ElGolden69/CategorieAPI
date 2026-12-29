
using CategorieAPI.Models;
using CategorieAPI.Repositories;
using CategorieAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CategorieAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategorieService _service;

        public CategoriesController(ICategorieService service)
        {
            _service = service;
        }

        // GET: api/categories
        [HttpGet]
        public ActionResult<IEnumerable<Categorie>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        // GET: api/categories/5
        [HttpGet("{id}")]
        public ActionResult<Categorie> GetById(int id)
        {
            var categorie = _service.GetById(id);

            if (categorie == null)
            {
                return NotFound("Catégorie introuvable.");
            }

            return Ok(categorie);
        }

        // POST: api/categories
        [HttpPost]
        public IActionResult Add(Categorie categorie)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _service.Add(categorie);

            return Ok("Catégorie ajoutée avec succès.");
        }

        // PUT: api/categories/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, Categorie categorie)
        {
            bool result = _service.Update(id, categorie);

            if (!result)
            {
                return NotFound("Catégorie introuvable.");
            }

            return Ok("Catégorie modifiée avec succès.");
        }

        // DELETE: api/categories/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool result = _service.Delete(id);

            if (!result)
            {
                return NotFound("Catégorie introuvable.");
            }

            return Ok("Catégorie supprimée avec succès.");
        }
    }
}
