<?php
include "db_conn.php";
$id = $_GET["id"];

if (isset($_POST["submit"])) {
  $nom_patient = $_POST['nom_patient'];
  $prenom_patient = $_POST['prenom_patient'];
  $email_client = $_POST['email_client'];
  $date_rendez = $_POST['date_rendez'];
  $service = $_POST['service'];
  $telephone = $_POST['telephone'];

  $sql = "UPDATE `rendez_vous` SET `nom_patient`='$nom_patient',`prenom_patient`='$prenom_patient',`email_client`='$email_client',`date_rendez`='$date_rendez',`service`='$service',`telephone`='$telephone' WHERE id = $id";

  $result = mysqli_query($conn, $sql);

  if ($result) {
    header("Location: rendez_vous.php?msg=Data updated successfully");
    exit(); // Terminates the script after redirection
  } else {
    echo "Failed: " . mysqli_error($conn);
  }
}

// Fetching the existing data to pre-fill the form fields
$sql = "SELECT * FROM `rendez_vous` WHERE id = $id LIMIT 1";
$result = mysqli_query($conn, $sql);
$row = mysqli_fetch_assoc($result);
?>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta content="width=device-width, initial-scale=1, maximum-scale=1, shrink-to-fit=no" name="viewport">
  <title>Modifier Rendez-vous</title>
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
                <h4>Modifier Rendez-vous</h4>
              </div>
              <div class="card-body">
                <form action="" method="post">
                  <div class="row mb-3">
                    <div class="form-group col">
                      <label for="nom_patient">Nom du patient:</label>
                      <input type="text" class="form-control" id="nom_patient" name="nom_patient" value="<?php echo $row['nom_patient'] ?>">
                    </div>
                    <div class="form-group col">
                      <label for="prenom_patient">Prénom du patient:</label>
                      <input type="text" class="form-control" id="prenom_patient" name="prenom_patient" value="<?php echo $row['prenom_patient'] ?>">
                    </div>
                  </div>
                  <div class="form-group mb-3">
                    <label for="email_client">Email du client:</label>
                    <input type="email" class="form-control" id="email_client" name="email_client" value="<?php echo $row['email_client'] ?>">
                  </div>
                  <div class="form-group mb-3">
                    <label for="date_rendez">Date du rendez-vous:</label>
                    <input type="date" class="form-control" id="date_rendez" name="date_rendez" value="<?php echo $row['date_rendez'] ?>">
                  </div>
                  <div class="form-group mb-3">
                    <label for="service">Service:</label>
                    <input type="text" class="form-control" id="service" name="service" value="<?php echo $row['service'] ?>">
                  </div>
                  <div class="form-group mb-3">
                    <label for="telephone">Numéro de téléphone:</label>
                    <input type="text" class="form-control" id="telephone" name="telephone" value="<?php echo $row['telephone'] ?>">
                  </div>
                  <button type="submit" class="btn btn-success" name="submit">Mettre à jour</button>
                  <a href="rendez_vous.php" class="btn btn-danger">Retour</a>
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
