using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce.Models
{
    public class Produit : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Entre 3 et 100 caractères.")]
        public string Nom { get; set; } = "";

        [Required(ErrorMessage = "La description est obligatoire.")]
        [StringLength(500, ErrorMessage = "500 caractères maximum.")]
        public string Description { get; set; } = "";

        [Range(0.01, 100000, ErrorMessage = "Le prix doit être entre 0.01 et 100000.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Prix { get; set; }

        [Range(typeof(decimal), "0", "100", ErrorMessage = "La promotion doit être entre 0 et 100 %.")]
        [Column(TypeName = "decimal(5,2)")]
        [Display(Name = "Promotion (%)")]
        public decimal ValeurPromotion { get; set; } = 0;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (ValeurPromotion != decimal.Round(ValeurPromotion, 2))
            {
                yield return new ValidationResult("Utilisez au maximum deux décimales.",
                    new[] { nameof(ValeurPromotion) });
            }
        }

        [NotMapped]
        public string TypePromotion =>
            ValeurPromotion > 0 ? "Pourcentage" : "Aucune";

        [Range(0, 10000, ErrorMessage = "Le stock doit être entre 0 et 10000.")]
        public int Stock { get; set; }

        [Required(ErrorMessage = "L'image est obligatoire.")]
        [Url(ErrorMessage = "L'adresse de l'image n'est pas valide.")]
        [Display(Name = "Image (URL)")]
        public string ImageUrl { get; set; } = "";

        [Range(1, 1000, ErrorMessage = "Choisissez une catégorie.")]
        [Display(Name = "Catégorie")]
        public int CategorieId { get; set; }// Clé étrangère : le produit appartient à une catégorie
        public Categorie? Categorie { get; set; } //une propriété de navigation permettant d'accéder à l'objet catégorie lorsqu'il est chargé.
    }
}
