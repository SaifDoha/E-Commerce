using System.Globalization;
using ECommerce.Data;
using ECommerce.Services;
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

// Permettre aux services d'accéder à la session de l utilisateur connecté
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<PanierService>(); //ajout du service PanierService pour gérer le panier d'achat

builder.Services.AddScoped<EmailService>();
var app = builder.Build();

// Activer les sessions
app.UseSession();

app.MapStaticAssets();
app.MapRazorPages();
app.Run();