using ECommerce.Models;
using ECommerce.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ECommerce.Pages.Utilisateur
{
    public class PanierModel : PageModel
    {
        private readonly ProduitService _produitService;
        private readonly PanierService _panierService;
        public PanierModel(ProduitService produitService,
                           PanierService panierService)
        {
            _produitService = produitService;
            _panierService = panierService;
        }

        public List<ArticlePanier> Articles { get; set; }= new List<ArticlePanier>();
        public Dictionary<int, Produit> Produits { get; set; } = new Dictionary<int, Produit>();
        public decimal Total { get; set; } = 0;
        public bool PanierValide { get; set; } = true;

        // Afficher le panier
        public void OnGet()
        {
            Articles = _panierService.ObtenirPanier();
            Produits = _produitService.ProduitsDuPanier(Articles);
            foreach (var article in Articles)
            {
                Produit? produit = Produits.GetValueOrDefault(article.ProduitId);
                if (produit == null)
                {
                    PanierValide = false;
                    continue;
                }

                if (!_produitService.QuantiteDisponible(produit, article.Quantite))
                {
                    PanierValide = false;
                }
                Total += _produitService.CalculerPrixFinal(produit) * article.Quantite;
            }
        }

        // Ajouter un article au panier
        public IActionResult OnPostAjouter(int produitId, int quantite)
        {
            string? erreur =_panierService.Ajouter(produitId, quantite);
            if (erreur != null)
            {
                TempData["Erreur"] = erreur;
            }

            return RedirectToPage("Panier");
        }

        // Modifier la quantité
        public IActionResult OnPostModifier(int produitId, int quantite)
        {
            string? erreur =_panierService.ModifierQuantite(produitId, quantite);

            if (erreur != null)
            {
                TempData["Erreur"] = erreur;
            }

            return RedirectToPage("Panier");
        }

        // Supprimer un article
        public IActionResult OnPostSupprimer(int produitId)
        {
            _panierService.Supprimer(produitId);

            return RedirectToPage("Panier");
        }

        // Vider le panier
        public IActionResult OnPostVider()
        {
            _panierService.Vider();

            return RedirectToPage("Panier");
        }
    }
}