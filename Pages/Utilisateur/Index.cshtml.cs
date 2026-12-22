using ECommerce.Data;
using ECommerce.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ECommerce.Pages.Utilisateur
{
    public class IndexModel : PageModel
    {
        private readonly ECommerceContext _context;

        public IndexModel(ECommerceContext context)
        {
            _context = context;
        }

        public List<Categorie> Categories { get; set; } = new List<Categorie>();
        public List<Produit> Produits { get; set; } = new List<Produit>();

        public void OnGet()
        {
            // Les 4 premières catégories (avec leur photo)
            Categories = _context.Categorie.Take(4).ToList();
            // Les 8 derniers produits ajoutés
            var requete = from p in _context.Produit
                          orderby p.Id descending
                          select p;
            Produits = requete.Take(8).ToList();
        }
    }
}
