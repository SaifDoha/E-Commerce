using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Models
{
    // Le compte sert à se connecter. Les coordonnées restent dans Client.
    //créer un index unique sur la colonne Email dans la base de données.
    [Index(nameof(Email), IsUnique = true)]
    public class Compte
    {
        public int Id { get; set; }

        [StringLength(256)]
        public string Email { get; set; } = "";

        // Le mot de passe n'est jamais enregistré en clair
        public string MotDePasseHash { get; set; } = "";

        // Clé étrangère : le compte appartient à un client
        public int ClientId { get; set; }
        public Client? Client { get; set; }
    }
}
