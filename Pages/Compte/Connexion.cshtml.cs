using System.ComponentModel.DataAnnotations;
using ECommerce.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ECommerce.Pages.Compte
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class ConnexionModel : PageModel
    {
        private readonly CompteService _compteService;

        public ConnexionModel(CompteService compteService)
        {
            _compteService = compteService;
        }

        [BindProperty]
        [Required(ErrorMessage = "Saisissez votre email.")]
        [EmailAddress(ErrorMessage = "Email non valide.")]
        [Display(Name = "Adresse e-mail")]
        public string Email { get; set; } = "";

        [BindProperty]
        [Display(Name = "Mot de passe")]
        public string? MotDePasse { get; set; }

        // Page à rouvrir après la connexion (ex : la validation de commande)
        [BindProperty(SupportsGet = true)]
        public string? ReturnUrl { get; set; }

        public bool EmailReconnu { get; private set; }

        public void OnGet()
        {
        }

        // Étape 1 : vérifier l'email
        public IActionResult OnPostEmail()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            EmailReconnu = _compteService.Existe(Email);
            if (!EmailReconnu)
            {
                ModelState.AddModelError("", "Aucun compte ne correspond à cet email.");
            }
            return Page();
        }

        // Étape 2 : vérifier le mot de passe
        public async Task<IActionResult> OnPostMotDePasse()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            EmailReconnu = true;
            if (string.IsNullOrEmpty(MotDePasse))
            {
                ModelState.AddModelError(nameof(MotDePasse), "Saisissez votre mot de passe.");
                return Page();
            }

            if (!await _compteService.Connecter(Email, MotDePasse))
            {
                ModelState.AddModelError("", "Votre mot de passe est incorrect.");
                return Page();
            }

            // Ne jamais rediriger vers un autre site
            return LocalRedirect(Url.IsLocalUrl(ReturnUrl) ? ReturnUrl! : "/");
        }
    }
}
