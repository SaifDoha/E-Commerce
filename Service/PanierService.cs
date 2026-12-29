using ECommerce.Models;
using System.Text.Json; //pour la sérialisation et désérialisation du panier

namespace ECommerce.Services
{
    public class PanierService
    {
        private readonly ProduitService _produitService;
        private readonly ISession _session; //pour accéder à la session de l'utilisateur connecté

        public PanierService(ProduitService produitService, IHttpContextAccessor accessor)
        {
            _produitService = produitService;
            _session = accessor.HttpContext!.Session;
        }

        // Récupérer le panier
        public List<ArticlePanier> ObtenirPanier()
        {
            string? json = _session.GetString("Panier"); //recuperer le panier de la session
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
        
        // Enregistrer le panier dans la session
        private void EnregistrerPanier(List<ArticlePanier> panier)
        {
            string json = JsonSerializer.Serialize(panier);//objet en json
           _session.SetString("Panier", json); //enregistrer le panier dans la session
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
            _session.Remove("Panier"); //supprimer le panier de la session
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