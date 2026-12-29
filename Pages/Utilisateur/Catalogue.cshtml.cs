using ECommerce.Data;
using ECommerce.Models;
using ECommerce.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ECommerce.Pages.Utilisateur
{
    public class CatalogueModel : PageModel
    {
        private readonly ECommerceContext _context;
        private readonly ProduitService _produitService;

        public CatalogueModel(ECommerceContext context, ProduitService produitService)
        {
            _context = context;
            _produitService = produitService;
        }
        public string Titre { get; set; } = "Tous les produits";
        public List<Categorie> Categories { get; set; } = new List<Categorie>();
        public List<Produit> Produits { get; set; } = new List<Produit>();
        [BindProperty(SupportsGet = true)] public int? CategorieId { get; set; }
        [BindProperty(SupportsGet = true)] public string? Recherche { get; set; }
        [BindProperty(SupportsGet = true)] public string? Tri { get; set; }

        public void OnGet()
        {
            if (CategorieId.HasValue)
            {
                Categorie? categorie = _context.Categorie.Find(CategorieId.Value);
                if (categorie != null)
                {
                    Titre = categorie.Nom;
                }
            }

            if (!string.IsNullOrEmpty(Recherche))
            {
                Titre = "Résultats pour : " + Recherche;
            }

            Produits = _produitService.Rechercher(CategorieId, Recherche, Tri);
        }
    }
}
