using ECommerce.Models;
using Microsoft.Extensions.Caching.Distributed;
using System.Security.Claims;
using System.Text.Json; //pour la sérialisation et désérialisation du panier

namespace ECommerce.Services
{
    public class PanierService
    {
        private readonly ProduitService _produitService;
        private readonly ISession _session; //panier du visiteur
        private readonly IDistributedCache _cache; //panier du client connecté
        private readonly string? _clientId; //null = visiteur

        public PanierService(ProduitService produitService, IHttpContextAccessor accessor,
                             IDistributedCache cache)
        {
            _produitService = produitService;
            _session = accessor.HttpContext!.Session;
            _cache = cache;
            // L'identifiant vient du cookie d'authentification, jamais d'un formulaire
            _clientId = accessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        // Chaque client a sa propre clé, ex : panier:client:5
        private static string CleClient(string clientId)
        {
            return "panier:client:" + clientId;
        }

        // Récupérer le panier du visiteur ou du client connecté
        public List<ArticlePanier> ObtenirPanier()
        {
            return LirePanier(_clientId);
        }

        private List<ArticlePanier> LirePanier(string? clientId)
        {
            string? json;
            if (clientId == null)
            {
                json = _session.GetString("Panier"); //visiteur : session
            }
            else
            {
                json = _cache.GetString(CleClient(clientId)); //client : cache
            }

            if (json == null)
            {
                return new List<ArticlePanier>();
            }
            List<ArticlePanier>? panier = JsonSerializer.Deserialize<List<ArticlePanier>>(json); //json en objet
            if (panier == null)
            {
                return new List<ArticlePanier>();
            }
            return panier;
        }

        // Enregistrer le panier au bon endroit
        private void EnregistrerPanier(List<ArticlePanier> panier)
        {
            EcrirePanier(_clientId, panier);
        }

        private void EcrirePanier(string? clientId, List<ArticlePanier> panier)
        {
            string json = JsonSerializer.Serialize(panier);//objet en json
            if (clientId == null)
            {
                _session.SetString("Panier", json);
            }
            else
            {
                _cache.SetString(CleClient(clientId), json, new DistributedCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromDays(30)
                });
            }
        }

        // À la connexion : ajouter le panier du visiteur à celui du client
        public void Fusionner(string clientId)
        {
            List<ArticlePanier> visiteur = LirePanier(null);
            if (visiteur.Count == 0)
            {
                return;
            }

            List<ArticlePanier> client = LirePanier(clientId);
            var produits = _produitService.ProduitsDuPanier(visiteur);
            foreach (var article in visiteur)
            {
                Produit? produit = produits.GetValueOrDefault(article.ProduitId);
                if (produit == null || produit.Stock <= 0)
                {
                    continue; // produit supprimé ou épuisé
                }

                ArticlePanier? existant = client.FirstOrDefault(a => a.ProduitId == article.ProduitId);
                if (existant == null)
                {
                    existant = new ArticlePanier();
                    existant.ProduitId = article.ProduitId;
                    client.Add(existant);
                }
                // Additionner sans dépasser le stock
                existant.Quantite = Math.Min(existant.Quantite + article.Quantite, produit.Stock);
            }

            EcrirePanier(clientId, client);
            _session.Remove("Panier");
        }

        // Ajouter un produit au panier
        public string? Ajouter(int produitId, int quantite)
        {
            Produit? produit = _produitService.Trouver(produitId);
            if (produit == null)
            {
                return "Produit introuvable.";
            }

            if (quantite <= 0)
            {
                return "Quantité invalide.";
            }

            // Récupérer le panier
            List<ArticlePanier> panier = ObtenirPanier();

            foreach (var article in panier)
            {
                if (article.ProduitId == produitId) //produit déjà dans le panier
                {
                    if (quantite > produit.Stock - article.Quantite)
                    {
                        return "Stock insuffisant.";
                    }
                    article.Quantite += quantite; // Mettre à jour la quantité de l'article existant dans le panier
                    EnregistrerPanier(panier);
                    return null;
                }
            }

            // Si le produit n'existe pas dans le panier
            if (!_produitService.QuantiteDisponible(produit, quantite))
            {
                return "Stock insuffisant.";
            }
            // Ajouter un nouvel article au panier

            ArticlePanier nouvelArticle = new ArticlePanier();
            nouvelArticle.ProduitId = produitId;
            nouvelArticle.Quantite = quantite;
            panier.Add(nouvelArticle);
            EnregistrerPanier(panier);
            return null;
        }

        // Modifier la quantité d'un article
        public string? ModifierQuantite(int produitId, int quantite)
        {
            Produit? produit = _produitService.Trouver(produitId);
            if (produit == null)
            {
                return "Produit introuvable.";
            }

            if (quantite <= 0)
            {
                return "Quantité invalide.";
            }

            if (!_produitService.QuantiteDisponible(produit, quantite))
            {
                return "Stock insuffisant.";
            }

            List<ArticlePanier> panier = ObtenirPanier();
            foreach (var article in panier)
            {
                if (article.ProduitId == produitId)
                {
                    article.Quantite = quantite;
                    EnregistrerPanier(panier);
                    return null;
                }
            }
            return "Article introuvable dans le panier.";
        }

        // Supprimer un article du panier
        public void Supprimer(int produitId)
        {
            List<ArticlePanier> panier = ObtenirPanier();

            ArticlePanier? articleASupprimer = null;

            foreach (var article in panier)
            {
                if (article.ProduitId == produitId)
                {
                    articleASupprimer = article;
                    break;
                }
            }

            if (articleASupprimer != null) // Si l'article est trouvé, le supprimer du panier
            {
                panier.Remove(articleASupprimer);
                EnregistrerPanier(panier);
            }
        }

        // Vider le panier
        public void Vider()
        {
            if (_clientId == null)
            {
                _session.Remove("Panier"); //supprimer le panier de la session
            }
            else
            {
                _cache.Remove(CleClient(_clientId));
            }
        }

        // Compter le nombre total d'articles du panier
        public int CompterArticles()
        {
            List<ArticlePanier> panier = ObtenirPanier();
            int compteur = 0;
            foreach (var article in panier)
            {
                compteur += article.Quantite;
            }
            return compteur;
        }

    }
}