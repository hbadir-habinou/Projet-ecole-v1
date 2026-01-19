<?php
include "db_conn.php";
$id = $_GET["id"];

if (isset($_POST["submit"])) {
  $first_name = $_POST['first_name'];
   $last_name = $_POST['last_name'];
   $email = $_POST['email'];
   $date_nais = $_POST['date_nais'];
   $lieu = $_POST['lieu'];
   $telephone = $_POST['telephone'];

  $sql = "UPDATE `patient` SET `first_name`='$first_name',`last_name`='$last_name',`email`='$email',`date_nais`='$date_nais',`lieu`='$lieu',`telephone`='$telephone' WHERE id = $id";

  $result = mysqli_query($conn, $sql);

  if ($result) {
    header("Location: patient.php?msg=Data updated successfully");
  } else {
    echo "Failed: " . mysqli_error($conn);
  }
}

?>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta content="width=device-width, initial-scale=1, maximum-scale=1, shrink-to-fit=no" name="viewport">
  <title>Modifier Patient</title>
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
                <h4>Modifier Patient</h4>
              </div>
              <div class="card-body">
              <?php
              $sql = "SELECT * FROM `patient` WHERE id = $id LIMIT 1";
              $result = mysqli_query($conn, $sql);
              $row = mysqli_fetch_assoc($result);
              ?>
              <form action="" method="post">
                  <div class="row mb-3">
                    <div class="form-group col">
                      <label for="first_name">First Name:</label>
                      <input type="text" class="form-control" id="first_name" name="first_name" value="<?php echo $row['first_name'] ?>">
                    </div>
                    <div class="form-group col">
                      <label for="last_name">Last Name:</label>
                      <input type="text" class="form-control" id="last_name" name="last_name" value="<?php echo $row['last_name'] ?>">
                    </div>
                  </div>
                  <div class="form-group mb-3">
                    <label for="email">Email:</label>
                    <input type="email" class="form-control" id="email" name="email" value="<?php echo $row['email'] ?>">
                  </div>
                  <div class="form-group mb-3">
                    <label for="date_nais">Date de Naissance:</label>
                    <input type="date" class="form-control" id="date_nais" name="date_nais" value="<?php echo $row['date_nais'] ?>">
                  </div>
                  <div class="form-group mb-3">
                    <label for="lieu">Lieu de Naissance:</label>
                    <input type="text" class="form-control" id="lieu" name="lieu" value="<?php echo $row['lieu'] ?>">
                  </div>
                  <div class="form-group mb-3">
                    <label for="telephone">Numero:</label>
                    <input type="text" class="form-control" id="telephone" name="telephone" value="<?php echo $row['telephone'] ?>">
                  </div>
                  <button type="submit" class="btn btn-success" name="submit">Mettre à jour</button>
                  <a href="patient.php" class="btn btn-danger">Retour</a>
                </form>
              </div>
            </div>
          </div>
        </div>
      </div> <!-- Here was a missing closing tag for the div element -->
    </section>
  </div>
</body>
</html>
