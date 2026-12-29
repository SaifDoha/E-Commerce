using ECommerce.Models;
using ECommerce.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ECommerce.Pages.Admin
{
    public class DeleteModel : PageModel
    {
        private readonly ProduitService _produitService;

        public DeleteModel(ProduitService produitService)
        {
            _produitService = produitService;
        }

        public Produit Produit { get; set; } = new Produit();

        //sert à récupérer le produit et à afficher la page de confirmation avant sa suppression.
        public IActionResult OnGet(int id)
        {
            Produit? produit = _produitService.Trouver(id);
            if (produit == null)
            {
                return NotFound();
            }

            Produit = produit;
            return Page();
        }

        public IActionResult OnPost(int id)
        {
            string? erreur = _produitService.Supprimer(id);
            if (erreur != null)
            {
                TempData["Erreur"] = erreur;
            }

            return RedirectToPage("Index");
        }
    }
}
