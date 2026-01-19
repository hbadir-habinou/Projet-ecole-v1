<?php
include "db_conn.php";
$id = $_GET["id"];

if (isset($_POST["submit"])) {
  $nom = $_POST['nom'];
  $prenom = $_POST['prenom'];
  $email = $_POST['email'];
  $date = $_POST['date'];
  $poste = $_POST['poste'];
  $telephone = $_POST['telephone'];

  $sql = "UPDATE `employe` SET `nom`='$nom',`prenom`='$prenom',`email`='$email',`date`='$date',`poste`='$poste',`telephone`='$telephone' WHERE id = $id";

  $result = mysqli_query($conn, $sql);

  if ($result) {
    header("Location: employe.php?msg=Data updated successfully");
    exit(); // Terminates the script after redirection
  } else {
    echo "Failed: " . mysqli_error($conn);
  }
}

// Fetching the existing data to pre-fill the form fields
$sql = "SELECT * FROM `employe` WHERE id = $id LIMIT 1";
$result = mysqli_query($conn, $sql);
$row = mysqli_fetch_assoc($result);
?>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta content="width=device-width, initial-scale=1, maximum-scale=1, shrink-to-fit=no" name="viewport">
  <title>Modifier Employé</title>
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
                <h4>Modifier Employé</h4>
              </div>
              <div class="card-body">
                <form action="" method="post">
                  <div class="row mb-3">
                    <div class="form-group col">
                      <label for="nom">Nom :</label>
                      <input type="text" class="form-control" id="nom" name="nom" value="<?php echo $row['nom'] ?>">
                    </div>
                    <div class="form-group col">
                      <label for="prenom">Prénom :</label>
                      <input type="text" class="form-control" id="prenom" name="prenom" value="<?php echo $row['prenom'] ?>">
                    </div>
                  </div>
                  <div class="form-group mb-3">
                    <label for="email">Email :</label>
                    <input type="email" class="form-control" id="email" name="email" value="<?php echo $row['email'] ?>">
                  </div>
                  <div class="form-group mb-3">
                    <label for="date">Date :</label>
                    <input type="date" class="form-control" id="date" name="date" value="<?php echo $row['date'] ?>">
                  </div>
                  <div class="form-group mb-3">
                    <label for="poste">Poste :</label>
                    <input type="text" class="form-control" id="poste" name="poste" value="<?php echo $row['poste'] ?>">
                  </div>
                  <div class="form-group mb-3">
                    <label for="telephone">Numéro de téléphone :</label>
                    <input type="text" class="form-control" id="telephone" name="telephone" value="<?php echo $row['telephone'] ?>">
                  </div>
                  <button type="submit" class="btn btn-success" name="submit">Mettre à jour</button>
                  <a href="employe.php" class="btn btn-danger">Retour</a>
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
