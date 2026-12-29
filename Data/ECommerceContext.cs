using ECommerce.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Data
{
    public class ECommerceContext : DbContext
    {
        public ECommerceContext(
            DbContextOptions<ECommerceContext> options)
            : base(options)
        {
        }

        public DbSet<Produit> Produit { get; set; } = default!;

        public DbSet<Categorie> Categorie { get; set; } = default!;

        public DbSet<Client> Client { get; set; } = default!;

        public DbSet<Commande> Commande { get; set; } = default!;

        public DbSet<LigneCommande> LigneCommande { get; set; } = default!;

        public DbSet<Compte> Compte { get; set; } = default!;
    }
}