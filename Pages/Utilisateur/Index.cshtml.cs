using ECommerce.Data;
using ECommerce.Models;
using ECommerce.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ECommerce.Pages.Utilisateur
{
    public class IndexModel : PageModel
    {
        private readonly ECommerceContext _context;
        private readonly ProduitService _produitService;

        public IndexModel(ECommerceContext context, ProduitService produitService)
        {
            _context = context;
            _produitService = produitService;
        }

        public List<Categorie> Categories { get; set; } = new List<Categorie>();
        public List<Produit> Promotions { get; set; } = new List<Produit>();
        public List<Produit> Produits { get; set; } = new List<Produit>();

        public void OnGet()
        {
            // Les 4 premières catégories (avec leur photo)
            Categories = _context.Categorie.Take(4).ToList();

            Promotions = _produitService.Promotions();
            Produits = _produitService.ObtenirTous();
        }
    }
}
