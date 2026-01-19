<!DOCTYPE html>
<html lang="fr">

<head>
  <meta charset="UTF-8">
  <meta content="width=device-width, initial-scale=1, maximum-scale=1, shrink-to-fit=no" name="viewport">
  <title>Otika- Connexion Admin</title>
  <!-- General CSS Files -->
  <link rel="stylesheet" href="site_principal/assets/css/app.min.css">
  <link rel="stylesheet" href="site_principal/assets/bundles/bootstrap-social/bootstrap-social.css">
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
          <div class="col-12 col-sm-8 offset-sm-2 col-md-6 offset-md-3 col-lg-6 offset-lg-3 col-xl-4 offset-xl-4">
            <div class="card card-primary">
              <div class="card-header">
                <h4>Login</h4>
              </div>
              <div class="card-body">
                <form method="POST" action="" class="needs-validation" novalidate="">
                  <div class="form-group">
                    <label for="email">Adresse Mail</label>
                    <input id="email" type="email" class="form-control" name="email" tabindex="1" required autofocus>
                    <div class="invalid-feedback">
                      Entrer votre Adresse Mail
                    </div>
                  </div>
                  <div class="form-group">
                    <div class="d-block">
                      <label for="password" class="control-label">Mot de Passe</label>
                    </div>
                    <input id="password" type="password" class="form-control" name="password" tabindex="2" required>
                    <div class="invalid-feedback">
                      Entrer votre Mot de Passe
                    </div>
                  </div>
                  <div class="form-group">
                    <div class="custom-control custom-checkbox">
                      <input type="checkbox" name="remember" class="custom-control-input" tabindex="3" id="remember-me">
                      <label class="custom-control-label" for="remember-me">Se Souvenir de Moi</label>
                    </div>
                  </div>
                  <div class="form-group">
                    <button type="submit" class="btn btn-primary btn-lg btn-block" tabindex="4">
                      Se Connecter
                    </button>
                    <div class="mt-5 text-muted text-center">Vous n'avez pas de Compte<a href="inscription_admin.php"> Créer-en un </a>
                    </div>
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
  <script src="site_principal/assets/js/app.min.js"></script>
  <!-- JS Libraies -->
  <!-- Page Specific JS File -->
  <!-- Template JS File -->
  <script src="site_principal/assets/js/scripts.js"></script>
  <!-- Custom JS File -->
  <script src="site_principal/assets/js/custom.js"></script>
</body>

</html>

<?php
// Inclure le fichier de connexion à la base de données
include_once 'site_principal/db_conn.php';

// Vérifier si le formulaire a été soumis
if ($_SERVER["REQUEST_METHOD"] == "POST") {
    // Récupérer les valeurs du formulaire
    $email = $_POST['email'];
    $password = $_POST['password'];

    // Préparer une requête SQL pour vérifier les informations de connexion
    $query = "SELECT * FROM admin WHERE email = '$email' AND password = '$password'";
    $result = mysqli_query($conn, $query);

    // Vérifier si la requête a renvoyé une ligne (les informations de connexion sont correctes)
    if (mysqli_num_rows($result) == 1) {
        // Rediriger l'utilisateur vers dashboard.php
        header("Location: site_principal/dashboard.php");
        exit;
    } else {
        // Afficher un message d'erreur si les informations de connexion sont incorrectes
        echo "<script>alert('Les informations de connexion sont incorrectes. Veuillez réessayer.')</script>";
        // Rafraîchir la page actuelle pour afficher le message d'erreur
        echo "<script>window.location.href = 'index.php';</script>";
        exit;
    }
}
?>
