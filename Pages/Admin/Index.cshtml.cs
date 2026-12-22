using ECommerce.Data;
using ECommerce.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ECommerce.Pages.Admin
{
    public class IndexModel : PageModel
    {
        private readonly ECommerceContext _context;

        public IndexModel(ECommerceContext context)
        {
            _context = context;
        }
        //list de Produit vide
        public List<Produit> Produits { get; set; } = new List<Produit>();

        public void OnGet()
        {
            Produits = _context.Produit.ToList();
        }
    }
}
