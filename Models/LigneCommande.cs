using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce.Models
{
    // Une ligne = un produit dans une commande, avec sa quantité
    public class LigneCommande
    {
        public int Id { get; set; }

        // Clé étrangère : la ligne appartient à une commande
        public int CommandeId { get; set; }
        public Commande? Commande { get; set; }

        // Clé étrangère : la ligne concerne un produit
        public int ProduitId { get; set; }
        public Produit? Produit { get; set; }
        public int Quantite { get; set; } = 1;

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixUnitaire { get; set; }
    }
}
