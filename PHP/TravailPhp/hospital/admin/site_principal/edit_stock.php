<?php
include "db_conn.php";
$id = $_GET["id"];

if (isset($_POST["submit"])) {
  $nom_produit = $_POST['nom_produit'];
  $categorie = $_POST['categorie'];
  $quantite = $_POST['quantite'];
  $fournisseur = $_POST['fournisseur'];
  $date_reception = $_POST['date_reception'];
  $lieu_stockage = $_POST['lieu_stockage'];
  $prix = $_POST['prix'];
  $total = $prix * $quantite; // Calcul automatique du prix total

  $sql = "UPDATE `stock` SET `nom_produit`='$nom_produit',`categorie`='$categorie',`quantite`='$quantite',`fournisseur`='$fournisseur',`date_reception`='$date_reception',`lieu_stockage`='$lieu_stockage',`prix`='$prix',`total`='$total' WHERE id = $id";

  $result = mysqli_query($conn, $sql);

  if ($result) {
    header("Location: stock.php?msg=Data updated successfully");
    exit(); // Terminates the script after redirection
  } else {
    echo "Failed: " . mysqli_error($conn);
  }
}

// Fetching the existing data to pre-fill the form fields
$sql = "SELECT * FROM `stock` WHERE id = $id LIMIT 1";
$result = mysqli_query($conn, $sql);
$row = mysqli_fetch_assoc($result);
?>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta content="width=device-width, initial-scale=1, maximum-scale=1, shrink-to-fit=no" name="viewport">
  <title>Modifier Stock</title>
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
  <div id="app">
    <section class="section">
      <div class="container mt-5">
        <div class="row">
          <div class="col-12 col-sm-10 offset-sm-1 col-md-8 offset-md-2 col-lg-8 offset-lg-2 col-xl-8 offset-xl-2">
            <div class="card card-primary">
              <div class="card-header">
                <h4>Modifier Stock</h4>
              </div>
              <div class="card-body">
                <form action="" method="post">
                  <div class="form-group mb-3">
                    <label for="nom_produit">Nom Produit :</label>
                    <input type="text" class="form-control" id="nom_produit" name="nom_produit" value="<?php echo $row['nom_produit'] ?>">
                  </div>
                  <div class="form-group mb-3">
                    <label for="categorie">Catégorie :</label>
                    <select class="form-control" id="categorie" name="categorie">
                      <option value="médicament" <?php if($row['categorie'] == 'médicament') echo 'selected'; ?>>Médicament</option>
                      <option value="équipement médical" <?php if($row['categorie'] == 'équipement médical') echo 'selected'; ?>>Équipement Médical</option>
                      <option value="consommable" <?php if($row['categorie'] == 'consommable') echo 'selected'; ?>>Consommable</option>
                      <option value="ménagers" <?php if($row['categorie'] == 'ménagers') echo 'selected'; ?>>Ménagers</option>
                    </select>
                  </div>
                  <div class="form-group mb-3">
                    <label for="quantite">Quantité :</label>
                    <input type="number" class="form-control" id="quantite" name="quantite" value="<?php echo $row['quantite'] ?>">
                  </div>
                  <div class="form-group mb-3">
                    <label for="fournisseur">Fournisseur :</label>
                    <input type="text" class="form-control" id="fournisseur" name="fournisseur" value="<?php echo $row['fournisseur'] ?>">
                  </div>
                  <div class="form-group mb-3">
                    <label for="date_reception">Date de Réception :</label>
                    <input type="date" class="form-control" id="date_reception" name="date_reception" value="<?php echo $row['date_reception'] ?>">
                  </div>
                  <div class="form-group mb-3">
                    <label for="lieu_stockage">Lieu de Stockage :</label>
                    <select class="form-control" id="lieu_stockage" name="lieu_stockage">
                      <option value="entrepot" <?php if($row['lieu_stockage'] == 'entrepot') echo 'selected'; ?>>Entrepôt</option>
                      <option value="pharmacie" <?php if($row['lieu_stockage'] == 'pharmacie') echo 'selected'; ?>>Pharmacie</option>
                      <option value="salle de stockage" <?php if($row['lieu_stockage'] == 'salle de stockage') echo 'selected'; ?>>Salle de Stockage</option>
                    </select>
                  </div>
                  <div class="form-group mb-3">
                    <label for="prix">Prix :</label>
                    <input type="number" class="form-control" id="prix" name="prix" value="<?php echo $row['prix'] ?>">
                  </div>
                  <div class="form-group mb-3">
                    <label for="total">Total :</label>
                    <input type="number" class="form-control" id="total" name="total" value="<?php echo $row['total'] ?>" readonly>
                  </div>
                  <button type="submit" class="btn btn-success" name="submit">Mettre à jour</button>
                  <a href="stock.php" class="btn btn-danger">Retour</a>
                </form>
              </div>
            </div>
          </div>
        </div>
      </div>
    </section>
  </div>
</body>
</html>
