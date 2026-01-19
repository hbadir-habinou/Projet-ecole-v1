<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta content="width=device-width, initial-scale=1, maximum-scale=1, shrink-to-fit=no" name="viewport">
  <title>Otika-Ajout Stock</title>
  <!-- General CSS Files -->
  <link rel="stylesheet" href="assets/css/app.min.css">
  <link rel="stylesheet" href="assets/bundles/jquery-selectric/selectric.css">
  <!-- Template CSS -->
  <link rel="stylesheet" href="assets/css/style.css">
  <link rel="stylesheet" href="assets/css/components.css">
  <!-- Custom style CSS -->
  <link rel="stylesheet" href="assets/css/custom.css">
  <link rel='shortcut icon' type='image/x-icon' href='assets/img/favicon.ico' />
</head>
<body>
  <div class="loader"></div>
  <div id="app">
    <section class="section">
      <div class="container mt-5">
        <div class="row">
          <div class="col-12 col-sm-10 offset-sm-1 col-md-8 offset-md-2 col-lg-8 offset-lg-2 col-xl-8 offset-xl-2">
            <div class="card card-primary">
              <div class="card-header">
                <h4>Ajouter Un Stock</h4>
              </div>
              <div class="card-body">
                <?php
                include 'db_conn.php';
                if ($_SERVER["REQUEST_METHOD"] == "POST") {
                    $nom_produit = $_POST['nom_produit'];
                    $categorie = $_POST['categorie'];
                    $quantite = $_POST['quantite'];
                    $fournisseur = $_POST['fournisseur'];
                    $date_reception = $_POST['date_reception'];
                    $lieu_stockage = $_POST['lieu_stockage'];
                    $prix = $_POST['prix'];
                    // Calcul automatique du total
                    $total = $quantite * $prix;
                    $sql = "INSERT INTO stock (nom_produit, categorie, quantite, fournisseur, date_reception, lieu_stockage, prix, total)
                    VALUES ('$nom_produit', '$categorie', '$quantite', '$fournisseur', '$date_reception', '$lieu_stockage', '$prix', '$total')";
                    if ($conn->query($sql) === TRUE) {
                        echo "Nouveau stock ajouté avec succès";
                        header("Location: stock.php");
                        exit();
                    } else {
                        echo "Erreur: " . $sql . "<br>" . $conn->error;
                    }
                    $conn->close();
                }
                ?>
                <form method="POST">
                  <div class="form-group">
                    <label for="nom_produit">Nom du Produit</label>
                    <input id="nom_produit" type="text" class="form-control" name="nom_produit" autofocus>
                  </div>
                  <div class="form-group">
                    <label for="categorie">Catégorie</label>
                    <select id="categorie" class="form-control" name="categorie">
                      <option value="médicament">Médicament</option>
                      <option value="équipement médical">Équipement Médical</option>
                      <option value="consomable">Consomable</option>
                      <option value="ménagers">Ménagers</option>
                    </select>
                  </div>
                  <div class="form-group">
                    <label for="quantite">Quantité</label>
                    <input id="quantite" type="number" class="form-control" name="quantite">
                  </div>
                  <div class="form-group">
                    <label for="fournisseur">Fournisseur</label>
                    <input id="fournisseur" type="text" class="form-control" name="fournisseur">
                  </div>
                  <div class="form-group">
                    <label for="date_reception">Date de Réception</label>
                    <input id="date_reception" type="date" class="form-control" name="date_reception">
                  </div>
                  <div class="form-group">
                    <label for="lieu_stockage">Lieu de Stockage</label>
                    <select id="lieu_stockage" class="form-control" name="lieu_stockage">
                      <option value="entrepot">Entrepôt</option>
                      <option value="pharmacie">Pharmacie</option>
                      <option value="salle de stockage">Salle de Stockage</option>
                    </select>
                  </div>
                  <div class="form-group">
                    <label for="prix">Prix Unitaire</label>
                    <input id="prix" type="number" step="0.01" class="form-control" name="prix">
                  </div>
                  <div class="form-group">
                    <button type="submit" class="btn btn-primary btn-lg btn-block">
                      Ajouter un Stock
                    </button>
                  </div>
                </form>
              </div>
            </div>
          </div>
        </div>
      </div>
    </section>
  </div>
  <!-- General JS Scripts -->
  <script src="assets/js/app.min.js"></script>
  <!-- JS Libraies -->
  <script src="assets/bundles/jquery-selectric/jquery.selectric.min.js"></script>
  <!-- Template JS File -->
  <script src="assets/js/scripts.js"></script>
  <!-- Custom JS File -->
  <script src="assets/js/custom.js"></script>
</body>
</html>
