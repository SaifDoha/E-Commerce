using ECommerce.Data;
using ECommerce.Models;
using ECommerce.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Pages.Utilisateur
{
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

        // Récupérer les informations du formulaire
        [BindProperty]
        public Client Client { get; set; } = new Client();

        public List<LigneCommande> Lignes { get; set; } = new List<LigneCommande>();

        public decimal Total { get; set; } = 0;

        public bool CoordonneesEnSession { get; private set; }

        // Afficher la page de validation
        public IActionResult OnGet()
        {
            if (!ChargerPanier())
            {
                return RedirectToPage("Panier");
            }

            // Seule la session du navigateur autorise le préremplissage.
            int? clientId = HttpContext.Session.GetInt32("ClientId");
            if (clientId.HasValue)
            {
                Client? existant = _context.Client.Find(clientId.Value);
                if (existant != null)
                {
                    Client = existant;
                    CoordonneesEnSession = true;
                }
            }

            return Page();
        }

        // Confirmer la commande
        public IActionResult OnPost(int[] produits, int[] quantites, decimal[] prix)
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

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Créer la commande sans accepter d'identifiant client du formulaire.
            Commande commande = new Commande();
            commande.Lignes = Lignes;
            commande.EstPayee = false;

            try
            {
                // Commencer une transaction
                using var transaction = _context.Database.BeginTransaction();
                // Vérifier et diminuer le stock
                foreach (var ligne in Lignes)
                {
                    int resultat = _context.Produit.Where(p => p.Id == ligne.ProduitId
                            && p.Stock >= ligne.Quantite
                            && p.Prix == ligne.Produit!.Prix
                            && p.ValeurPromotion == ligne.Produit!.ValeurPromotion)
                        .ExecuteUpdate(p => p.SetProperty(
                            produit => produit.Stock,
                            produit => produit.Stock - ligne.Quantite));

                    if (resultat == 0)
                    {
                        TempData["Erreur"] = "Le prix ou le stock a changé. Vérifiez votre panier.";
                        return RedirectToPage("Panier");
                    }
                }

                commande.Client = ObtenirClient();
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

            HttpContext.Session.SetInt32("ClientId", commande.ClientId);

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

        private Client ObtenirClient()
        {
            string nom = Client.Nom.Trim();
            string prenom = Client.Prenom.Trim();
            string email = Client.Email.Trim();

            // Le verrou évite deux créations simultanées dans cette transaction.
            Client? client = _context.Client
                .FromSqlRaw("SELECT * FROM [Client] WITH (UPDLOCK, HOLDLOCK)")
                .OrderBy(c => c.Id)
                .FirstOrDefault(c => c.Nom.Trim() == nom &&
                                     c.Prenom.Trim() == prenom &&
                                     c.Email.Trim() == email);

            if (client == null)
            {
                client = new Client();
                client.Nom = nom;
                client.Prenom = prenom;
                client.Email = email;
                _context.Client.Add(client);
            }

            // Ces coordonnées peuvent changer à chaque commande.
            client.Telephone = Client.Telephone.Trim();
            client.Adresse = Client.Adresse.Trim();
            client.Ville = Client.Ville.Trim();

            return client;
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