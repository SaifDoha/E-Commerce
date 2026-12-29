using System.ComponentModel.DataAnnotations;
using ECommerce.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ECommerce.Pages.Compte
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class InscriptionModel : PageModel
    {
        private readonly CompteService _compteService;

        public InscriptionModel(CompteService compteService)
        {
            _compteService = compteService;
        }

        [BindProperty]
        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        [StringLength(50, ErrorMessage = "50 caractères maximum.")]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(50, ErrorMessage = "50 caractères maximum.")]
        public string Nom { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "L'email est obligatoire.")]
        [EmailAddress(ErrorMessage = "Email non valide.")]
        [StringLength(256, ErrorMessage = "256 caractères maximum.")]
        [Display(Name = "Adresse e-mail")]
        public string Email { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Entre 8 et 100 caractères.")]
        [Display(Name = "Mot de passe")]
        public string MotDePasse { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Confirmez le mot de passe.")]
        [Compare(nameof(MotDePasse), ErrorMessage = "Les mots de passe sont différents.")]
        [Display(Name = "Confirmer le mot de passe")]
        public string Confirmation { get; set; } = "";

        [BindProperty(SupportsGet = true)]
        public string? ReturnUrl { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            string? erreur = await _compteService.Inscrire(Nom, Prenom, Email, MotDePasse);
            if (erreur != null)
            {
                ModelState.AddModelError("", erreur);
                return Page();
            }

            return LocalRedirect(Url.IsLocalUrl(ReturnUrl) ? ReturnUrl! : "/");
        }
    }
}
