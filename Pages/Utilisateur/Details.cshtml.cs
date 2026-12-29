using ECommerce.Data;
using ECommerce.Models;
using ECommerce.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ECommerce.Pages.Utilisateur
{
    public class DetailsModel : PageModel
    {
        private readonly ECommerceContext _context;
        private readonly ProduitService _produitService;
        public DetailsModel(ECommerceContext context, ProduitService produitService)
        {
            _context = context;
            _produitService = produitService;
        }
        public Produit Produit { get; set; } = new Produit();
        public string NomCategorie { get; set; } = "";

        public IActionResult OnGet(int id)
        {
            Produit? produit = _produitService.Trouver(id);
            if (produit == null)
            {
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
