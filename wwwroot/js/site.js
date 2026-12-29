// Affiche l'aperçu de l'image quand on tape son adresse
function afficherImage() {
    var adresse = document.getElementById("image").value;
    document.getElementById("apercu").src = adresse;
}

// Aperçu du formulaire. Le serveur recalcule le prix lors de l'achat.
const prixInitial = document.getElementById("Produit_Prix");
const promotion = document.getElementById("Produit_ValeurPromotion");
const apercuPrix = document.getElementById("apercu-prix");

function afficherPrixFinal() {
    if (!prixInitial.validity.valid || !promotion.validity.valid) {
        apercuPrix.value = "";
        return;
    }

    // Calcul en centimes pour arrondir les demi-centimes vers le haut.
    const centimes = Math.round(prixInitial.valueAsNumber * 100);
    const taux = Math.round(promotion.valueAsNumber * 100);
    const prixFinal = Math.round(centimes * (10000 - taux) / 10000) / 100;
    apercuPrix.value = "Prix final " + prixFinal.toFixed(2) + " DH";
}

if (prixInitial && promotion && apercuPrix) {
    prixInitial.addEventListener("input", afficherPrixFinal);
    promotion.addEventListener("input", afficherPrixFinal);
    afficherPrixFinal();
}
