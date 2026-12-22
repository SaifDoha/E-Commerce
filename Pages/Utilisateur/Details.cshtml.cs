using ECommerce.Data;
using ECommerce.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ECommerce.Pages.Utilisateur 
{
    public class DetailsModel : PageModel
    {
        private readonly ECommerceContext _context;
        public DetailsModel(ECommerceContext context) {
            _context = context;
        }
        public Produit Produit { get; set; } = new Produit();
        public string NomCategorie { get; set; } = "";

        public IActionResult OnGet(int id) {

            Produit? produit = _context.Produit.Find(id);
            if (produit == null) {
                return NotFound();
            }
            Produit = produit;
            Categorie? categorie = _context.Categorie.Find(produit.CategorieId);
            if (categorie != null)
            {
                NomCategorie = categorie.Nom;
            }
            return Page();
        }
    }
}
