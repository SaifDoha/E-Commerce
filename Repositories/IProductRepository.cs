using ECommerce.Models;

namespace ECommerce.Repositories
{
    public interface IProductRepository
    {
        Produit? Trouver(int id);
        List<Produit> ObtenirTous();
        List<Produit> ObtenirPromotions();//récupérer les produits en promotion
        List<Produit> Rechercher(int? categorieId, string? recherche);
        Dictionary<int, Produit> TrouverParIds(int[] ids);

        void Ajouter(Produit produit);
        bool Modifier(Produit produit);
        bool Supprimer(int id);
        bool DiminuerStock(int id, int quantite, decimal prixAttendu, decimal promotionAttendue);
    }
}