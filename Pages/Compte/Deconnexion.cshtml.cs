using ECommerce.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ECommerce.Pages.Compte
{
    public class DeconnexionModel : PageModel
    {
        private readonly CompteService _compteService;

        public DeconnexionModel(CompteService compteService)
        {
            _compteService = compteService;
        }

        public IActionResult OnGet()
        {
            return LocalRedirect("/");
        }

        // La déconnexion passe par POST, pour qu'un simple lien ne puisse pas la déclencher
        public async Task<IActionResult> OnPost()
        {
            await _compteService.Deconnecter();
            return LocalRedirect("/");
        }
    }
}
