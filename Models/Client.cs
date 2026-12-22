using System.ComponentModel.DataAnnotations;

namespace ECommerce.Models
{
    public class Client
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(50)]
        public string Nom { get; set; } = "";

        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        [StringLength(50)]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = "";

        [Required(ErrorMessage = "L'email est obligatoire.")]
        [EmailAddress(ErrorMessage = "Email non valide.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Le téléphone est obligatoire.")]
        [Phone(ErrorMessage = "Téléphone non valide.")]
        [Display(Name = "Téléphone")]
        public string Telephone { get; set; } = "";

        [Required(ErrorMessage = "L'adresse est obligatoire.")]
        [StringLength(200)]
        public string Adresse { get; set; } = "";

        [Required(ErrorMessage = "La ville est obligatoire.")]
        [StringLength(100)]
        public string Ville { get; set; } = "";

        // Un client passe plusieurs commandes (relation 1 → plusieurs)
        public List<Commande> Commandes { get; set; } = new List<Commande>();
    }
}
