using ECommerce.Data;
using ECommerce.Models;
using ECommerce.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ECommerce.Pages.Admin
{
    public class CreateModel : PageModel
    {
        private readonly ECommerceContext _context;
        private readonly ProduitService _produitService;

        public CreateModel(ECommerceContext context, ProduitService produitService)
        {
            _context = context;
            _produitService = produitService;
        }

        [BindProperty]
        public Produit Produit { get; set; } = new Produit();

        // Pour la liste déroulante des catégories
        public List<Categorie> Categories { get; set; } = new List<Categorie>();

        public void OnGet()
        {
            Categories = _context.Categorie.ToList();
        }

        public IActionResult OnPost()                            // clic sur "Créer le produit"
        {
            if (ModelState.IsValid == false)                     // une règle [Required]/[Range] n'est pas respectée
            {
                Categories = _context.Categorie.ToList();
                return Page();                                   // on réaffiche le formulaire avec les erreurs
            }
            _produitService.Ajouter(Produit);
            return RedirectToPage("Index");                      // retour à la liste
        }
    }
}
