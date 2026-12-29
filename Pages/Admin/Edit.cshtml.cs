using ECommerce.Data;
using ECommerce.Models;
using ECommerce.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ECommerce.Pages.Admin
{
    public class EditModel : PageModel
    {
        private readonly ECommerceContext _context;
        private readonly ProduitService _produitService;

        public EditModel(ECommerceContext context, ProduitService produitService)
        {
            _context = context;
            _produitService = produitService;
        }
        //remplie le produit d apres le formulaire
        [BindProperty]
        public Produit Produit { get; set; } = new Produit();

        // Pour la liste déroulante des catégories
        public List<Categorie> Categories { get; set; } = new List<Categorie>();

        public IActionResult OnGet(int id)
        {
            Produit? produit = _produitService.Trouver(id);
            if (produit == null)
            {
                return NotFound();
            }

            Produit = produit;
            Categories = _context.Categorie.ToList();
            return Page();
        }

        public IActionResult OnPost()
        {
            if (ModelState.IsValid == false)
            {
                Categories = _context.Categorie.ToList();
                return Page();
            }

            if (!_produitService.Modifier(Produit))
            {
                return NotFound();
            }

            return RedirectToPage("Index");
        }
    }
}
