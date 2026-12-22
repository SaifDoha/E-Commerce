using ECommerce.Data;
using ECommerce.Models;
using ECommerce.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ECommerce.Pages.Utilisateur
{
    public class PanierModel : PageModel
    {
        private readonly ECommerceContext _context; 
        private readonly PanierService _panierService;
        public PanierModel(ECommerceContext context,
                           PanierService panierService)
        {
            _context = context;
            _panierService = panierService;
        }

        public List<ArticlePanier> Articles { get; set; }= new List<ArticlePanier>();
        public List<Produit> Produits { get; set; }= new List<Produit>();
        public decimal Total { get; set; } = 0;
        public bool PanierValide { get; set; } = true;

        // Afficher le panier
        public void OnGet()
        {
            Articles = _panierService.ObtenirPanier();
            foreach (var article in Articles)
            {
                Produit? produit =_context.Produit.Find(article.ProduitId);
                if (produit != null)
                {
                    Produits.Add(produit);
                    if (article.Quantite < 1 || article.Quantite > produit.Stock)
                    {
                        PanierValide = false;
                    }
                    Total += produit.Prix * article.Quantite;
                }
                else
                {
                    PanierValide = false;
                }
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