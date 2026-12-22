using ECommerce.Data;
using ECommerce.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ECommerce.Pages.Admin
{
    public class EditModel : PageModel
    {
        private readonly ECommerceContext _context;

        public EditModel(ECommerceContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Produit Produit { get; set; } = new Produit();

        // Pour la liste déroulante des catégories
        public List<Categorie> Categories { get; set; } = new List<Categorie>();

        public IActionResult OnGet(int id)
        {
            Produit? produit = _context.Produit.Find(id);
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

            _context.Produit.Update(Produit);
            _context.SaveChanges();

            return RedirectToPage("Index");
        }
    }
}
