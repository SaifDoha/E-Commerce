using ECommerce.Data;
using ECommerce.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Pages.Utilisateur
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class CommandesModel : PageModel
    {
        private readonly ECommerceContext _context;
        public CommandesModel(ECommerceContext context)
        {
            _context = context;
        }

        public List<Commande> Commandes { get; set; } = new List<Commande>();

        public void OnGet()
        {
            // Récupérer l'identifiant du client
            int? clientId = HttpContext.Session.GetInt32("ClientId");
            if (clientId == null)
            {
                return;
            }

            Commandes = _context.Commande
                .AsNoTracking()
                .Where(c => c.ClientId == clientId.Value)
                .Include(c => c.Lignes)
                .ThenInclude(l => l.Produit)
                .OrderByDescending(c => c.DateCommande)
                .ThenByDescending(c => c.Id)
                .ToList();
        }
    }
}