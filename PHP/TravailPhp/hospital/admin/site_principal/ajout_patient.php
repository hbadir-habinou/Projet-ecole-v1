<!DOCTYPE html>
<html lang="en">
<!-- auth-register.php  21 Nov 2019 04:05:01 GMT -->
<head>
  <meta charset="UTF-8">
  <meta content="width=device-width, initial-scale=1, maximum-scale=1, shrink-to-fit=no" name="viewport">
  <title>Otika-Ajout Patient</title>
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
                <h4>Ajouter Un Patient</h4>
              </div>
              <div class="card-body">
                <?php
                // Inclure le fichier de connexion à la base de données
                include 'db_conn.php';

                // Vérifier si le formulaire a été soumis
                if ($_SERVER["REQUEST_METHOD"] == "POST") {
                    // Récupérer les données du formulaire
                    $first_name = $_POST['first_name'];
                    $last_name = $_POST['last_name'];
                    $email = $_POST['email'];
                    $date_nais = $_POST['date_nais'];
                    $lieu = $_POST['lieu'];
                    $telephone = $_POST['telephone'];

                    // Préparer et exécuter la requête SQL d'insertion
                    $sql = "INSERT INTO patient (first_name, last_name, email, date_nais, lieu, telephone)
                    VALUES ('$first_name', '$last_name', '$email', '$date_nais', '$lieu', '$telephone')";

                    if ($conn->query($sql) === TRUE) {
                        echo "Nouveau patient ajouté avec succès";
                        // Redirection vers patient.php
                        header("Location: patient.php");
                        exit();
                    } else {
                        echo "Erreur: " . $sql . "<br>" . $conn->error;
                    }

                    // Fermer la connexion à la base de données
                    $conn->close();
                }
                ?>
                <form method="POST">
                  <div class="row">
                    <div class="form-group col-6">
                      <label for="first_name">Nom</label>
                      <input id="first_name" type="text" class="form-control" name="first_name" autofocus>
                    </div>
                    <div class="form-group col-6">
                      <label for="last_name">Prenom</label>
                      <input id="last_name" type="text" class="form-control" name="last_name">
                    </div>
                    <div class="form-group col-6">
                      <label for="telephone">Numéro Téléphonique</label>
                      <input id="telephone" type="text" class="form-control" name="telephone">
                    </div>
                  </div>
                  <div class="form-group">
                    <label for="date_nais">Date de Naissance</label>
                    <input id="date_nais" type="date" class="form-control" name="date_nais">
                    <div class="invalid-feedback">
                    </div>
                  </div>
                  <div class="form-group">
                    <label for="lieu">Lieu de Naissance</label>
                    <input id="lieu" type="text" class="form-control" name="lieu">
                    <div class="invalid-feedback">
                    </div>
                  </div>

                  <div class="form-group">
                    <label for="email">Email</label>
                    <input id="email" type="email" class="form-control" name="email">
                    <div class="invalid-feedback">
                    </div>
                  </div>
                   
                  
                  
                  <div class="form-group">
                    <button type="submit" class="btn btn-primary btn-lg btn-block">
                      Ajouter un Patient
                    </button>  </>
                    <button type="submit" class="btn btn-danger btn-lg btn-block">
                      Retour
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
  <script src="assets/bundles/jquery-pwstrength/jquery.pwstrength.min.js"></script>
  <script src="assets/bundles/jquery-selectric/jquery.selectric.min.js"></script>
  <!-- Template JS File -->
  <script src="assets/js/scripts.js"></script>
  <!-- Custom JS File -->
  <script src="assets/js/custom.js"></script>
</body>


<!-- auth-register.php -->
</html>
