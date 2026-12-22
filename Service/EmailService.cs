using ECommerce.Models;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace ECommerce.Services
{
    public class EmailService
    {
        private static readonly CultureInfo Francais = CultureInfo.GetCultureInfo("fr-FR");

        private static string Montant(decimal prix)
        {
            return prix.ToString("N2", Francais) + " DH";
        }

        // Version texte pour les messageries qui n'affichent pas le HTML.
        public string PreparerMail(Commande commande)
        {
            var message = new StringBuilder();
            message.AppendLine($"NEXORA • Commande n° {commande.Id} du {commande.DateCommande:dd/MM/yyyy}");
            message.AppendLine("Merci pour votre commande !");
            foreach (var ligne in commande.Lignes)
            {
                string nom = ligne.Produit?.Nom ?? $"Produit n° {ligne.ProduitId}";
                message.AppendLine($"{nom} — {ligne.Quantite} × {Montant(ligne.PrixUnitaire)} = {Montant(ligne.PrixUnitaire * ligne.Quantite)}");
            }
            decimal total = commande.Lignes.Sum(l => l.Quantite * l.PrixUnitaire);
            message.AppendLine($"Total à payer à la livraison : {Montant(total)}");
            message.AppendLine($"Livraison : {commande.Client?.Adresse}, {commande.Client?.Ville}");
            return message.ToString();
        }

        // Une ligne par produit. Les valeurs saisies sont encodées avant insertion dans le HTML.
        private static string AfficherArticle(LigneCommande ligne)
        {
            string nom = WebUtility.HtmlEncode(ligne.Produit?.Nom ?? $"Produit n° {ligne.ProduitId}");
            string image = "";
            if (Uri.TryCreate(ligne.Produit?.ImageUrl, UriKind.Absolute, out var url)
                && url.Scheme == Uri.UriSchemeHttps)
            {
                image = $"""
                    <td width="66" style="padding:14px 0;border-bottom:1px solid #E8EDF0">
                        <img src="{WebUtility.HtmlEncode(url.AbsoluteUri)}" alt="" width="52" height="52"
                             style="display:block;border:0;border-radius:8px;object-fit:contain;background:#F4F6F8">
                    </td>
                    """;
            }

            return $"""
                <tr>
                    {image}
                    <td style="padding:16px 10px 16px 0;border-bottom:1px solid #E8EDF0;overflow-wrap:anywhere;word-break:break-word">
                        <strong style="font-size:16px;color:#0B2538">{nom}</strong>
                        <div style="margin-top:5px;font-size:14px;color:#536879">{ligne.Quantite} × {Montant(ligne.PrixUnitaire)}</div>
                    </td>
                    <td align="right" style="padding:16px 0;border-bottom:1px solid #E8EDF0;font-size:16px;color:#0B2538;font-weight:bold;white-space:nowrap">
                        {Montant(ligne.PrixUnitaire * ligne.Quantite)}
                    </td>
                </tr>
                """;
        }

        public string PreparerMailHtml(Commande commande)
        {
            var client = commande.Client ?? throw new InvalidOperationException("Client introuvable.");
            var articles = new StringBuilder();
            decimal total = 0;
            foreach (var ligne in commande.Lignes)
            {
                // Chaque article a sa propre table pour accepter les produits sans photo.
                articles.AppendLine($"""
                    <table role="presentation" width="100%" cellspacing="0" cellpadding="0" style="border-collapse:collapse">
                        {AfficherArticle(ligne)}
                    </table>
                    """);
                total += ligne.Quantite * ligne.PrixUnitaire;
            }

            string date = commande.DateCommande.ToString("d MMMM yyyy", Francais);
            string prenom = WebUtility.HtmlEncode(client.Prenom.Trim());
            string adresse = WebUtility.HtmlEncode(client.Adresse);
            string ville = WebUtility.HtmlEncode(client.Ville);
            return $$"""
                <!doctype html>
                <html lang="fr">
                <head>
                    <meta charset="utf-8">
                    <meta name="viewport" content="width=device-width, initial-scale=1">
                    <title>NEXORA • Commande n° {{commande.Id}}</title>
                    <style>
                        @media only screen and (max-width:520px) {
                            .fond { padding:12px 6px !important; }
                            .contenu { padding-left:17px !important; padding-right:17px !important; }
                            .titre { font-size:26px !important; }
                            .total { display:block !important; text-align:left !important; width:auto !important; }
                        }
                    </style>
                </head>
                <body style="margin:0;background:#F4F6F8;font-family:Arial,sans-serif;color:#0B2538">
                <div style="display:none;max-height:0;overflow:hidden">Votre commande est confirmée. {{Montant(total)}} à régler à la livraison.</div>
                <table role="presentation" width="100%" cellspacing="0" cellpadding="0" bgcolor="#F4F6F8">
                    <tr><td align="center" class="fond" style="padding:32px 12px">
                        <table role="presentation" width="100%" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF"
                               style="max-width:600px;border:1px solid #DCE7EC;border-radius:18px;border-spacing:0;overflow:hidden;font-family:Arial,sans-serif">
                            <tr><td class="contenu" bgcolor="#0B2538" style="padding:22px 32px;border-radius:17px 17px 0 0">
                                <table role="presentation" width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td style="font-weight:bold;font-size:24px;letter-spacing:1px;color:#FFFFFF">NEXORA<span style="color:#FF6B4A">.</span></td>
                                        <td align="right" style="font-size:14px;color:#D6E8ED">Commande n° {{commande.Id}}</td>
                                    </tr>
                                </table>
                            </td></tr>
                            <tr><td class="contenu" style="padding:30px 32px 26px">
                                <div style="color:#287A50;font-size:14px;font-weight:bold;line-height:21px">&#10003; &nbsp;Commande confirmée</div>
                                <h1 class="titre" style="font-size:32px;line-height:1.2;margin:12px 0 8px;color:#0B2538;overflow-wrap:anywhere">Merci, {{prenom}} !</h1>
                                <p style="font-size:15px;line-height:23px;color:#536879;margin:0">Nous avons bien enregistré votre commande du {{date}}.</p>
                                <h2 style="font-size:18px;color:#0B2538;margin:30px 0 0;padding-bottom:12px;border-bottom:2px solid #14566A">Vos articles</h2>
                                {{articles}}
                                <table role="presentation" width="100%" cellspacing="0" cellpadding="0" bgcolor="#E6F0F3"
                                       style="margin-top:20px;border-radius:12px;color:#0E4355">
                                    <tr><td style="padding:18px 20px">
                                        <table role="presentation" width="100%" cellspacing="0" cellpadding="0">
                                            <tr>
                                                <td class="total" style="font-size:15px;font-weight:bold;line-height:24px;color:#14566A">Total à payer à la livraison</td>
                                                <td class="total" align="right" style="font-size:24px;line-height:32px;font-weight:bold;color:#0B2538">{{Montant(total)}}</td>
                                            </tr>
                                        </table>
                                    </td></tr>
                                </table>
                                <h2 style="font-size:16px;color:#0B2538;margin:26px 0 6px">Adresse de livraison</h2>
                                <p style="font-size:15px;color:#536879;line-height:22px;margin:0;overflow-wrap:anywhere">{{adresse}}<br>{{ville}}</p>
                            </td></tr>
                            <tr><td class="contenu" bgcolor="#F8FAFB" style="border-top:1px solid #E8EDF0;border-radius:0 0 17px 17px;padding:19px 32px;color:#536879;font-size:13px;line-height:20px">
                                Pour toute question, répondez à cet e-mail en indiquant le numéro de votre commande.
                            </td></tr>
                        </table>
                    </td></tr>
                </table>
                </body>
                </html>
                """;
        }

        public void EnvoyerMail(Commande commande)
        {
            if (commande.Client == null)
            {
                throw new InvalidOperationException("Client de la commande introuvable.");
            }

            EnvoyerMessage(commande.Client.Email, $"NEXORA • Commande n° {commande.Id} confirmée",
                PreparerMail(commande), PreparerMailHtml(commande));
        }


        // Utiliser le même compte Gmail pour l'envoi et pour l'authentification.
        internal void EnvoyerMessage(string destinataire, string sujet, string contenu, string? html = null)
        {
            string email = "saifdoha71@gmail.com";
            string? motDePasse = Environment.GetEnvironmentVariable("SMTP_PASSWORD");

            // Visual Studio peut avoir démarré avant la création de la variable Windows.
            if (string.IsNullOrWhiteSpace(motDePasse) && OperatingSystem.IsWindows())
            {
                motDePasse = Environment.GetEnvironmentVariable("SMTP_PASSWORD", EnvironmentVariableTarget.User);
            }

            if (string.IsNullOrWhiteSpace(motDePasse))
            {
                throw new InvalidOperationException("La configuration SMTP est incomplète.");
            }

            // Gmail affiche les mots de passe d'application par groupes de caractères.
            motDePasse = motDePasse.Replace(" ", "").Trim();

            using MailMessage mail = new MailMessage();
            mail.From = new MailAddress(email, "NEXORA");
            mail.To.Add(new MailAddress(destinataire.Trim()));
            mail.Subject = sujet;

            // La messagerie choisit la version HTML ou la version texte.
            mail.SubjectEncoding = Encoding.UTF8;
            mail.BodyEncoding = Encoding.UTF8;
            mail.Body = contenu;
            if (html != null)
            {
                mail.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(html, Encoding.UTF8, "text/html"));
            }

            using SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.EnableSsl = true;
            smtp.Timeout = 15000;
            smtp.Credentials = new NetworkCredential(email, motDePasse);
            smtp.Send(mail);
        }
    }
}
