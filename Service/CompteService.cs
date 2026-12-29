using System.Security.Claims;
using ECommerce.Data;
using ECommerce.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services
{
    public class CompteService
    {
        private readonly ECommerceContext _context;
        private readonly PanierService _panierService;//pour conserver les produits hors connection
        private readonly HttpContext _http;
        private readonly PasswordHasher<Compte> _hasher = new PasswordHasher<Compte>();

        public CompteService(ECommerceContext context, PanierService panierService,
                             IHttpContextAccessor accessor)
        {
            _context = context;
            _panierService = panierService;
            _http = accessor.HttpContext!;
        }

        private static string Normaliser(string email)
        {
            return email.Trim().ToLowerInvariant();
        }

        // Étape 1 de la connexion : l'email a-t-il un compte ?
        public bool Existe(string email)
        {
            string recherche = Normaliser(email);
            return _context.Compte.Any(c => c.Email == recherche);
        }

        // Étape 2 : vérifier le mot de passe, puis connecter
        public async Task<bool> Connecter(string email, string motDePasse)
        {
            string recherche = Normaliser(email);
            Compte? compte = _context.Compte
                .Include(c => c.Client)
                .FirstOrDefault(c => c.Email == recherche);

            if (compte == null || _hasher.VerifyHashedPassword(
                    compte, compte.MotDePasseHash, motDePasse) == PasswordVerificationResult.Failed)
            {
                return false;
            }

            await OuvrirSession(compte);
            return true;
        }

        // Créer le client et son compte. Retourne un message en cas d'erreur.
        public async Task<string?> Inscrire(string nom, string prenom, string email, string motDePasse)
        {
            const string dejaUtilise = "Un compte existe déjà avec cet email.";
            if (Existe(email))
            {
                return dejaUtilise;
            }

            Compte compte = new Compte();
            compte.Email = Normaliser(email);
            compte.MotDePasseHash = _hasher.HashPassword(compte, motDePasse);
            compte.Client = new Client
            {
                Nom = nom.Trim(),
                Prenom = prenom.Trim(),
                Email = email.Trim()
                // Téléphone, adresse et ville sont demandés à la première commande.
            };
            _context.Compte.Add(compte);

            try
            {
                _context.SaveChanges();
            }
            catch (DbUpdateException) when (Existe(email)) // deux inscriptions en même temps
            {
                return dejaUtilise;
            }

            await OuvrirSession(compte);
            return null;
        }

        // Créer le cookie d'authentification et récupérer le panier du visiteur
        private async Task OuvrirSession(Compte compte)
        {
            string clientId = compte.ClientId.ToString();
            var infos = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, clientId),
                new Claim(ClaimTypes.GivenName, compte.Client!.Prenom)
            };
            var identite = new ClaimsIdentity(infos, CookieAuthenticationDefaults.AuthenticationScheme);

            await _http.SignInAsync(new ClaimsPrincipal(identite));
            _panierService.Fusionner(clientId);
        }

        public async Task Deconnecter()
        {
            _http.Session.Clear();
            await _http.SignOutAsync();
        }
    }
}
