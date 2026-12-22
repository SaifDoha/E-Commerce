namespace ECommerce.Models
{
    public class Commande
    {
        public int Id { get; set; }

        public DateTime DateCommande { get; set; } = DateTime.Now;

        // Clé étrangère : la commande appartient à un client
        public int ClientId { get; set; }
        public Client? Client { get; set; }

        public bool EstPayee { get; set; } = false;

        // Une commande contient plusieurs lignes (relation 1 → plusieurs)
        public List<LigneCommande> Lignes { get; set; } = new List<LigneCommande>();
    }
}
