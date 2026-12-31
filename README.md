# NEXORA

NEXORA est un site de commerce électronique en ASP.NET Core Razor Pages et SQL Server : catalogue, panier, commandes, comptes clients et espace d'administration des produits.

## Fonctionnalités

- Catalogue par catégorie, fiche produit et prix en promotion
- Panier du visiteur gardé en session, fusionné avec celui du client quand il se connecte
- Inscription et connexion par cookie, mots de passe hachés
- Commande avec contrôle du stock et des modifications simultanées
- Historique des commandes et message de confirmation
- Ajout, modification et suppression de produits et de promotions

## Architecture

```
Pages/          interface (Razor Pages)
Service/        règles métier : panier, compte, produits, e-mail
Repositories/   accès aux produits
Strategies/     calcul des promotions
Data/, Models/  Entity Framework Core et entités
```

Deux patrons de conception structurent le code :

- **Repository** : `ProduitService` dépend de `IProductRepository`, pas d'Entity Framework.
- **Stratégie** : le calcul du prix passe par `IStrategiePromotion`. Un nouveau type de promotion s'ajoute avec une nouvelle classe.

```csharp
public interface IStrategiePromotion
{
    decimal CalculerPrix(decimal prix, decimal valeur);
}
```

## Lancer le projet

Il faut le SDK .NET 10 et SQL Server LocalDB, installé avec Visual Studio.

```bash
git clone https://github.com/SaifDoha/E-Commerce.git
cd E-Commerce
dotnet tool install --global dotnet-ef
dotnet ef database update
dotnet run
```

La chaîne de connexion se trouve dans `appsettings.json`.

## Prochaine étape

Réserver l'espace d'administration à un rôle administrateur.

Doha Saif, étudiante ingénieure ILISI, FST Mohammedia
