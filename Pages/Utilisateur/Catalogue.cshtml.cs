using ECommerce.Data;
using ECommerce.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ECommerce.Pages.Utilisateur
{
    public class CatalogueModel : PageModel
    {
        private readonly ECommerceContext _context;

        public CatalogueModel(ECommerceContext context)
        {
            _context = context;
        }
        public string Titre { get; set; } = "Tous les produits";
        public List<Categorie> Categories { get; set; } = new List<Categorie>();
        public List<Produit> Produits { get; set; } = new List<Produit>();
        [BindProperty(SupportsGet = true)] public int? CategorieId { get; set; }
        [BindProperty(SupportsGet = true)] public string? Recherche { get; set; }
        [BindProperty(SupportsGet = true)] public string? Tri { get; set; }

        public void OnGet()
        {
            var requete = from p in _context.Produit select p;
            // 1. Filtrer par catégorie
            if (CategorieId != null)
            {
                requete = from p in requete
                          where p.CategorieId == CategorieId
                          select p;

                Categorie? categorie = _context.Categorie.Find(CategorieId);
                if (categorie != null)
                {
                    Titre = categorie.Nom;
                }
            }
            // 2. Rechercher un mot dans le nom
            if (Recherche != null && Recherche != "")
            {
                requete = from p in requete
                          where p.Nom.Contains(Recherche)
                          select p;

                Titre = "Résultats pour : " + Recherche;
            }
            // 3. Trier
            if (Tri == "prix_croissant")
            {
                requete = from p in requete orderby p.Prix select p;
            }
            else if (Tri == "prix_decroissant")
            {
                requete = from p in requete orderby p.Prix descending select p;
            }
            else
            {
                requete = from p in requete orderby p.Nom select p;
            }

            Produits = requete.ToList();
        }
    }
}
