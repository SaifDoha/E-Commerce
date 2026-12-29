using ECommerce.Data;
using ECommerce.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ECommerceContext _context;
        public ProductRepository(ECommerceContext context)
        {
            _context = context;
        }
        public Produit? Trouver(int id)
        {
            return _context.Produit.Find(id);
        }
        public List<Produit> ObtenirTous()
        {
            return _context.Produit.AsNoTracking().ToList();
        }

        public List<Produit> ObtenirPromotions()
        {
            return _context.Produit.AsNoTracking()
                .Where(p => p.ValeurPromotion > 0)
                .OrderByDescending(p => p.ValeurPromotion)
                .ThenByDescending(p => p.Id)
                .ToList();
        }

        public List<Produit> Rechercher(int? categorieId, string? recherche)
        {
            var requete = _context.Produit.AsNoTracking();

            if (categorieId.HasValue)
            {
                requete = requete.Where(p => p.CategorieId == categorieId.Value);
            }

            if (!string.IsNullOrEmpty(recherche))
            {
                requete = requete.Where(p => p.Nom.Contains(recherche));
            }

            return requete.OrderBy(p => p.Nom).ToList();
        }

        public Dictionary<int, Produit> TrouverParIds(int[] ids)
        {
            // EF suit les produits existants pour les associer aux lignes de commande.
            return _context.Produit
                .Where(p => ids.Contains(p.Id))
                .ToDictionary(p => p.Id);
        }

        public void Ajouter(Produit produit)
        {
            _context.Produit.Add(produit);
            _context.SaveChanges();
        }

        public bool Modifier(Produit produit)
        {
            Produit? existant = Trouver(produit.Id);
            if (existant == null)
            {
                return false;
            }

            _context.Entry(existant).CurrentValues.SetValues(produit);
            _context.SaveChanges();
            return true;
        }

        public bool Supprimer(int id)
        {
            // La condition et la suppression forment une seule opération SQL.
            int supprimes = _context.Produit
                .Where(p => p.Id == id && !_context.LigneCommande.Any(l => l.ProduitId == p.Id))
                .ExecuteDelete();

            return supprimes == 1;
        }

        //Diminuer le stock lors de la confirmation d'une commande.
        public bool DiminuerStock(int id, int quantite, decimal prixAttendu, decimal promotionAttendue)
        {
            // La page de validation a déjà ouvert la transaction de la commande.
            int resultat = _context.Produit
                .Where(p => p.Id == id && p.Stock >= quantite
                    && p.Prix == prixAttendu && p.ValeurPromotion == promotionAttendue)
                .ExecuteUpdate(m => m.SetProperty(p => p.Stock, p => p.Stock - quantite));

            return resultat == 1;
        }
    }
}
