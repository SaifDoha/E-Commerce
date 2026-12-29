using ECommerce.Data;
using ECommerce.Models;
using ECommerce.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ECommerce.Pages.Utilisateur
{
    [Authorize] // il faut être connecté pour commander
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class ValidationModel : PageModel
    {
        private readonly ECommerceContext _context;
        private readonly ProduitService _produitService;
        private readonly PanierService _panierService;
        private readonly EmailService _emailService;

        public ValidationModel(ECommerceContext context, ProduitService produitService,
                               PanierService panierService, EmailService emailService)
        {
            _context = context;
            _produitService = produitService;
            _panierService = panierService;
            _emailService = emailService;
        }

        // La fiche est chargée depuis la base pour le compte connecté.
        public Client Client { get; private set; } = new Client();

        public List<LigneCommande> Lignes { get; set; } = new List<LigneCommande>();

        public decimal Total { get; set; } = 0;

        public bool CoordonneesEnregistrees { get; private set; }

        // Afficher la page de validation
        public IActionResult OnGet()
        {
            if (!ChargerPanier())
            {
                return RedirectToPage("Panier");
            }

            if (!ChargerClient())
            {
                return RedirectToPage("/Compte/Connexion");
            }
            // L'adresse est vide avant la première commande
            CoordonneesEnregistrees = !string.IsNullOrWhiteSpace(Client.Adresse);

            return Page();
        }

        // Confirmer la commande
        public async Task<IActionResult> OnPostAsync(int[] produits, int[] quantites, decimal[] prix)
        {
            if (!ChargerPanier())
            {
                return RedirectToPage("Panier");
            }

            // Comparer le récapitulatif aux valeurs relues sur le serveur.
            if (!produits.SequenceEqual(Lignes.Select(l => l.ProduitId)) ||
                !quantites.SequenceEqual(Lignes.Select(l => l.Quantite)) ||
                !prix.SequenceEqual(Lignes.Select(l => l.PrixUnitaire)))
            {
                TempData["Erreur"] = "Le panier ou le prix a changé. Vérifiez le nouveau total.";
                return RedirectToPage("Panier");
            }

            if (!ChargerClient())
            {
                return RedirectToPage("/Compte/Connexion");
            }

            // Seuls les trois champs de livraison peuvent modifier la fiche.
            bool livraisonValide = await TryUpdateModelAsync(Client, "Client",
                c => c.Telephone, c => c.Adresse, c => c.Ville);

            if (!livraisonValide)
            {
                return Page();
            }

            // Créer la commande sans accepter d'identifiant client du formulaire.
            Commande commande = new Commande();
            commande.Client = Client;
            commande.Lignes = Lignes;
            commande.EstPayee = false;

            try
            {
                // Commencer une transaction
                using var transaction = _context.Database.BeginTransaction();
                // Vérifier et diminuer le stock
                foreach (var ligne in Lignes)
                {
                    if (!_produitService.DiminuerStock(ligne))
                    {
                        TempData["Erreur"] = "Le prix ou le stock a changé. Vérifiez votre panier.";
                        return RedirectToPage("Panier");
                    }
                }

                _context.Commande.Add(commande);

                // Enregistrer le client, la commande et ses lignes ensemble.
                _context.SaveChanges();
                transaction.Commit();
            }
            catch (Exception)
            {
                TempData["Erreur"] = "Erreur lors de l'enregistrement de la commande.";
                return RedirectToPage("Panier");
            }

            // Vider le panier
            _panierService.Vider();

            // Afficher un message de succès
            TempData["Succes"] = $"Votre commande n° {commande.Id} a été enregistrée avec succès.";

            // Envoyer le mail
            try
            {
                _emailService.EnvoyerMail(commande);
            }
            catch (Exception)
            {
                TempData["AlerteMail"] = "La commande est enregistrée, mais le mail n'a pas été envoyé.";
            }
            return RedirectToPage("Panier");
        }

        // L'identifiant vient de la connexion, jamais du formulaire.
        private bool ChargerClient()
        {
            string? id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(id, out int clientId))
            {
                return false;
            }

            Client? client = _context.Client.Find(clientId);
            if (client == null)
            {
                return false;
            }

            Client = client;
            return true;
        }

        // Préparer les lignes pour le récapitulatif et la confirmation.
        private bool ChargerPanier()
        {
            List<ArticlePanier> panier = _panierService.ObtenirPanier();
            if (panier.Count == 0)
            {
                return false;
            }

            var produits = _produitService.ProduitsDuPanier(panier);
            foreach (var article in panier.OrderBy(a => a.ProduitId))
            {
                Produit? produit = produits.GetValueOrDefault(article.ProduitId);
                if (produit == null || !_produitService.QuantiteDisponible(produit, article.Quantite))
                {
                    TempData["Erreur"] = "Produit indisponible ou stock insuffisant.";

                    return false;
                }
                // Créer une ligne de commande pour chaque article du panier
                LigneCommande ligne = new LigneCommande();
                ligne.ProduitId = article.ProduitId;
                ligne.Produit = produit;
                ligne.Quantite = article.Quantite;
                ligne.PrixUnitaire = _produitService.CalculerPrixFinal(produit);

                Lignes.Add(ligne);

                // Calculer le total
                Total += ligne.PrixUnitaire * ligne.Quantite;
            }
            return true;
        }
    }
}