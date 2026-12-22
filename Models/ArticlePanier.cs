using System.Text.Json.Serialization;

namespace ECommerce.Models
{
    public class ArticlePanier
    {
        public int ProduitId { get; set; }
        public int Quantite { get; set; }
    }
}
