using ECommerce.Models;
using ECommerce.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ECommerce.Pages.Admin
{
    public class IndexModel : PageModel
    {
        private readonly ProduitService _produitService;

        public IndexModel(ProduitService produitService)
        {
            _produitService = produitService;
        }

        // Produits affichés dans la liste d’administration
        public List<Produit> Produits { get; set; } = new List<Produit>();

        public void OnGet()
        {
            Produits = _produitService.ObtenirTous();
        }
    }
}
