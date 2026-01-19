<!DOCTYPE html>
<html lang="fr">

<head>
  <meta charset="UTF-8">
  <meta content="width=device-width, initial-scale=1, maximum-scale=1, shrink-to-fit=no" name="viewport">
  <title>Otika - Admin Dashboard Template</title>
  <!-- General CSS Files -->
  <link rel="stylesheet" href="site_principal/assets/css/app.min.css">
  <link rel="stylesheet" href="site_principal/assets/bundles/jquery-selectric/selectric.css">
  <!-- Template CSS -->
  <link rel="stylesheet" href="site_principal/assets/css/style.css">
  <link rel="stylesheet" href="site_principal/assets/css/components.css">
  <!-- Custom style CSS -->
  <link rel="stylesheet" href="site_principal/assets/css/custom.css">
  <link rel='shortcut icon' type='image/x-icon' href='site_principal/assets/img/favicon.ico' />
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
                <h4>Inscription Administrateur</h4>
              </div>
              <div class="card-body">
                <?php
                // Inclure le fichier de connexion à la base de données
                include_once 'site_principal/db_conn.php';

                // Définir une variable pour stocker les messages d'erreur
                $errors = [];

                // Vérifier si le formulaire d'inscription a été soumis
                if ($_SERVER["REQUEST_METHOD"] == "POST") {
                    // Récupérer les valeurs du formulaire
                    $email = $_POST['email'];
                    $password = $_POST['password'];
                    $password_confirm = $_POST['password-confirm'];

                    // Vérifier si les mots de passe correspondent
                    if ($password !== $password_confirm) {
                        $errors[] = "Les mots de passe ne correspondent pas.";
                    }

                    // Vérifier si le tableau d'erreurs est vide
                    if (empty($errors)) {
                        // Préparer une requête SQL pour insérer les informations d'inscription dans la table admin
                        $query = "INSERT INTO client (email, password) VALUES ('$email', '$password')";
                        
                        // Exécuter la requête d'insertion
                        if (mysqli_query($conn, $query)) {
                            // Rediriger l'utilisateur vers index.php si l'inscription est réussie
                            header("Location: index.php");
                            exit;
                        } else {
                            // Afficher un message d'erreur si l'insertion a échoué
                            echo "<script>alert('Erreur lors de l'inscription. Veuillez réessayer.')</script>";
                        }
                    } else {
                        // Afficher les messages d'erreur
                        foreach ($errors as $error) {
                            echo "<script>alert('$error')</script>";
                        }
                    }
                }
                ?>
                <form method="POST">
                  <div class="row">
                    
                  </div>
                  <div class="form-group">
                    <label for="email">Adresse Mail</label>
                    <input id="email" type="email" class="form-control" name="email">
                    <div class="invalid-feedback">
                    </div>
                  </div>
                  <div class="row">
                    <div class="form-group col-6">
                      <label for="password" class="d-block">Mot de Passe</label>
                      <input id="password" type="password" class="form-control pwstrength" data-indicator="pwindicator"
                        name="password">
                      <div id="pwindicator" class="pwindicator">
                        <div class="bar"></div>
                        <div class="label"></div>
                      </div>
                    </div>
                    <div class="form-group col-6">
                      <label for="password2" class="d-block">Confirmation de Mot de Passe</label>
                      <input id="password2" type="password" class="form-control" name="password-confirm">
                    </div>
                  </div>
                  <div class="form-group">
                    <div class="custom-control custom-checkbox">
                      <input type="checkbox" name="agree" class="custom-control-input" id="agree">
                      <label class="custom-control-label" for="agree">Je déclare respecter la Charte Administrateur</label>
                    </div>
                  </div>
                  <div class="form-group">
                    <button type="submit" class="btn btn-primary btn-lg btn-block">
                      S'INSCRIRE
                    </button>
                  </div>
                </form>
              </div>
              <div class="mb-4 text-muted text-center">
                Déja un Compte? <a href="index.php">Se Connecter</a>
              </div>
            </div>
          </div>
        </div>
      </div>
    </section>
  </div>
  <!-- General JS Scripts -->
  <script src="site_principal/assets/js/app.min.js"></script>
  <!-- JS Libraies -->
  <script src="site_principal/assets/bundles/jquery-pwstrength/jquery.pwstrength.min.js"></script>
  <script src="site_principal/assets/bundles/jquery-selectric/jquery.selectric.min.js"></script>
  <!-- Page Specific JS File -->
  <script src="site_principal/assets/js/page/auth-register.js"></script>
  <!-- Template JS File -->
  <script src="site_principal/assets/js/scripts.js"></script>
  <!-- Custom JS File -->
  <script src="site_principal/assets/js/custom.js"></script>
</body>

</html>
