using ECommerce.Models;
using ECommerce.Repositories;
using ECommerce.Strategies;

namespace ECommerce.Services
{
    public class ProduitService
    {
        private readonly IProductRepository _repository;
        private readonly IStrategiePromotion _strategiePromotion;

        public ProduitService(IProductRepository repository, IStrategiePromotion strategiePromotion)
        {
            _repository = repository;
            _strategiePromotion = strategiePromotion;
        }

        // Le prix de base reste intact, même quand la promotion change.
        public decimal CalculerPrixFinal(Produit produit)
        {
            return _strategiePromotion.CalculerPrix(produit.Prix, produit.ValeurPromotion);
        }

        public Produit? Trouver(int id)
        {
            return _repository.Trouver(id);
        }

        public List<Produit> ObtenirTous()
        {
            return _repository.ObtenirTous();
        }

        public List<Produit> Promotions()
        {
            return _repository.ObtenirPromotions();
        }

        public List<Produit> Rechercher(int? categorieId, string? recherche, string? tri)
        {
            var produits = _repository.Rechercher(categorieId, recherche);

            // Le tri par prix doit suivre le montant affiché au client.
            if (tri == "prix_croissant")
            {
                return produits.OrderBy(CalculerPrixFinal).ToList();
            }
            if (tri == "prix_decroissant")
            {
                return produits.OrderByDescending(CalculerPrixFinal).ToList();
            }

            return produits;
        }

        // Une seule lecture des produits, même si le panier contient plusieurs articles.
        public Dictionary<int, Produit> ProduitsDuPanier(List<ArticlePanier> articles)
        {
            if (articles.Count == 0)
            {
                return new Dictionary<int, Produit>();
            }

            int[] ids = articles.Select(a => a.ProduitId).Distinct().ToArray();
            return _repository.TrouverParIds(ids);
        }

        public bool QuantiteDisponible(Produit produit, int quantite)
        {
            return quantite > 0 && quantite <= produit.Stock;
        }

        public bool DiminuerStock(LigneCommande ligne)
        {
            if (ligne.Produit == null || ligne.Quantite <= 0 ||
                ligne.PrixUnitaire != CalculerPrixFinal(ligne.Produit))
            {
                return false;
            }

            return _repository.DiminuerStock(ligne.ProduitId, ligne.Quantite,
                ligne.Produit.Prix, ligne.Produit.ValeurPromotion);
        }

        public void Ajouter(Produit produit)
        {
            _repository.Ajouter(produit);
        }

        public bool Modifier(Produit produit)
        {
            return _repository.Modifier(produit);
        }

        public string? Supprimer(int id)
        {
            if (!_repository.Supprimer(id) && _repository.Trouver(id) != null)
            {
                return "Ce produit figure dans une commande. Pour le retirer de la vente, passez son stock à zéro.";
            }

            return null;
        }
    }
}
