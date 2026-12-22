using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ECommerce.Pages
{
    public class IndexModel : PageModel
    {
        public IActionResult OnGet() //représente le résultat d'une action HTTP.
        {
            return RedirectToPage("/Utilisateur/Index");
        }
    }
}
