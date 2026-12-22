// Affiche l'aperçu de l'image quand on tape son adresse
function afficherImage() {
    var adresse = document.getElementById("image").value;
    document.getElementById("apercu").src = adresse;
}
