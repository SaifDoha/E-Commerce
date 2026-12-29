using System.Globalization;
using ECommerce.Data;
using ECommerce.Repositories;
using ECommerce.Services;
using ECommerce.Strategies;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

CultureInfo.DefaultThreadCurrentCulture =
    CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

// Connexion à la base de données
string connexion = builder.Configuration
    .GetConnectionString("ECommerceContext")!;

builder.Services.AddDbContext<ECommerceContext>(
    options => options.UseSqlServer(connexion));

builder.Services.AddRazorPages();

// Stockage des donnees de la sessions en mémoire
builder.Services.AddDistributedMemoryCache();
builder.Services.AddMemoryCache();

// Configuration des sessions
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60); // duree d expiration 1h
});

// Authentification par cookie
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Compte/Connexion"; // page ouverte si la connexion est obligatoire
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

// Permettre aux services d'accéder à la session de l utilisateur connecté
builder.Services.AddHttpContextAccessor();

// Les services et le repository partagent le même contexte EF pendant la requête.
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IStrategiePromotion, PromotionPourcentage>();
builder.Services.AddScoped<ProduitService>();
builder.Services.AddScoped<PanierService>(); //ajout du service PanierService pour gérer le panier d'achat

builder.Services.AddScoped<CompteService>(); //inscription, connexion et déconnexion
builder.Services.AddScoped<EmailService>();
var app = builder.Build();

// Activer les sessions
app.UseSession();

// Reconnaître le client connecté, puis vérifier ses droits
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages();
app.Run();