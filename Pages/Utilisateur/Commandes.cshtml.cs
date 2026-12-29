using ECommerce.Data;
using ECommerce.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ECommerce.Pages.Utilisateur
{
    [Authorize] // connexion obligatoire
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
            // Récupérer l'identifiant du client connecté
            int clientId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            Commandes = _context.Commande
                .AsNoTracking()
                .Where(c => c.ClientId == clientId)
                .Include(c => c.Lignes)
                .ThenInclude(l => l.Produit)
                .OrderByDescending(c => c.DateCommande)
                .ThenByDescending(c => c.Id)
                .ToList();
        }
    }
}