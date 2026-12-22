using ECommerce.Data;
using ECommerce.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Pages.Admin
{
    public class DeleteModel : PageModel
    {
        private readonly ECommerceContext _context;

        public DeleteModel(ECommerceContext context)
        {
            _context = context;
        }

        public Produit Produit { get; set; } = new Produit();

        //sert à récupérer le produit et à afficher la page de confirmation avant sa suppression.
        public IActionResult OnGet(int id)
        {
            Produit? produit = _context.Produit.Find(id);
            if (produit == null)
            {
                return NotFound();
            }

            Produit = produit;
            return Page();
        }

        public IActionResult OnPost(int id)
        {
            // Conserver les lignes des anciennes commandes liées au produit.
            int supprimes = _context.Produit
                .Where(p => p.Id == id && !_context.LigneCommande.Any(l => l.ProduitId == p.Id))
                .ExecuteDelete();

            if (supprimes == 0 && _context.Produit.Any(p => p.Id == id))
            {
                TempData["Erreur"] = "Ce produit figure dans une commande. Pour le retirer de la vente, passez son stock à zéro.";
            }

            return RedirectToPage("Index");
        }
    }
}
