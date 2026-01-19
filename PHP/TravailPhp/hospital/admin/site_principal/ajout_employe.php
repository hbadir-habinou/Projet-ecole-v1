<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta content="width=device-width, initial-scale=1, maximum-scale=1, shrink-to-fit=no" name="viewport">
  <title>Otika-Ajout Employé</title>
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
                <h4>Ajouter Un Employé</h4>
              </div>
              <div class="card-body">
                <?php
                // Inclure le fichier de connexion à la base de données
                include 'db_conn.php';

                // Vérifier si le formulaire a été soumis
                if ($_SERVER["REQUEST_METHOD"] == "POST") {
                    // Récupérer les données du formulaire
                    $nom = $_POST['nom'];
                    $prenom = $_POST['prenom'];
                    $email = $_POST['email'];
                    $date = $_POST['date'];
                    $poste = $_POST['poste'];
                    $telephone = $_POST['telephone'];

                    // Préparer et exécuter la requête SQL d'insertion
                    $sql = "INSERT INTO employe (nom, prenom, email, date, poste, telephone)
                    VALUES ('$nom', '$prenom', '$email', '$date', '$poste', '$telephone')";

                    if ($conn->query($sql) === TRUE) {
                        echo "Nouvel employé ajouté avec succès";
                        // Redirection vers employe.php
                        header("Location: employe.php");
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
                      <label for="nom">Nom</label>
                      <input id="nom" type="text" class="form-control" name="nom" autofocus>
                    </div>
                    <div class="form-group col-6">
                      <label for="prenom">Prenom</label>
                      <input id="prenom" type="text" class="form-control" name="prenom">
                    </div>
                    <div class="form-group col-6">
                      <label for="email">Email</label>
                      <input id="email" type="email" class="form-control" name="email">
                    </div>
                    <div class="form-group col-6">
                      <label for="telephone">Numéro Téléphonique</label>
                      <input id="telephone" type="text" class="form-control" name="telephone">
                    </div>
                  </div>
                  <div class="form-group">
                    <label for="date">Date</label>
                    <input id="date" type="date" class="form-control" name="date">
                  </div>
                  <div class="form-group">
                    <label for="poste">Poste</label>
                    <input id="poste" type="text" class="form-control" name="poste">
                  </div>
                  <div class="form-group">
                    <button type="submit" class="btn btn-primary btn-lg btn-block">
                      Ajouter un Employé
                    </button>  
                    <button type="reset" class="btn btn-danger btn-lg btn-block">
                      Effacer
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
</html>
