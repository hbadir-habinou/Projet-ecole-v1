<!DOCTYPE html>
<html lang="en">
<!-- auth-register.php  21 Nov 2019 04:05:01 GMT -->
<head>
  <meta charset="UTF-8">
  <meta content="width=device-width, initial-scale=1, maximum-scale=1, shrink-to-fit=no" name="viewport">
  <title>Otika-Rendez-vous</title>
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
                <h4>PRE-ENREGISTREMENT DE RENDEZ-VOUS</h4>
              </div>
              <div class="card-body">
                <div class="alert alert-warning" role="alert">
                  <strong>Attention:</strong> La prochaine étape nécessite une bonne connexion Internet car on Utilsera le Service Jotfrom pour renvoyer le Formulaire de reservation dans votre Boite Mail. Veuillez vous assurer d'avoir une connexion stable avant de continuer.
                  <i class="fas fa-exclamation-triangle"></i>
                </div>
                <?php
                if ($_SERVER["REQUEST_METHOD"] == "POST") {
                    include 'db_conn.php';
                    $nom_patient = $_POST['nom_patient'];
                    $prenom_patient = $_POST['prenom_patient'];
                    $email_client = $_POST['email_client'];
                    $date_rendez = $_POST['date_rendez'];
                    $service = $_POST['service'];
                    $telephone = $_POST['telephone'];
                    
                    $sql = "INSERT INTO rendez_vous (nom_patient, prenom_patient, email_client, date_rendez, service, telephone)
                    VALUES ('$nom_patient', '$prenom_patient', '$email_client', '$date_rendez', '$service', '$telephone')";

                    if ($conn->query($sql) === TRUE) {
                        echo '<div class="alert alert-success" role="alert">';
                        echo 'Nouveau patient ajouté avec succès.';
                        echo '</div>';
                        header("Location: jotfrom.html");
                        exit();
                    } else {
                        echo '<div class="alert alert-danger" role="alert">';
                        echo 'Erreur: ' . $sql . '<br>' . $conn->error;
                        echo '</div>';
                    }

                    $conn->close();
                }
                ?>
                <form method="POST">
                  <div class="row">
                    <div class="form-group col-6">
                      <label for="nom_patient">Nom</label>
                      <input id="nom_patient" type="text" class="form-control" name="nom_patient" autofocus>
                    </div>
                    <div class="form-group col-6">
                      <label for="prenom_patient">Prenom</label>
                      <input id="prenom_patient" type="text" class="form-control" name="prenom_patient">
                    </div>
                    <div class="form-group col-6">
                      <label for="email_client">Email</label>
                      <input id="email_client" type="email" class="form-control" name="email_client">
                    </div>
                    <div class="form-group col-6">
                      <label for="telephone">Numéro Téléphonique</label>
                      <input id="telephone" type="text" class="form-control" name="telephone">
                    </div>
                  </div>
                  <div class="form-group">
                    <label for="date_rendez">Date de Rendez-vous</label>
                    <input id="date_rendez" type="date" class="form-control" name="date_rendez">
                  </div>
                  <div class="form-group">
                    <label for="service">Service:</label>
                    <select class="form-control" id="service" name="service" required>
                      <option value="">Sélectionner un service</option>
                      <option value="Cardiologie">Cardiologie</option>
                      <option value="Pédiatrie">Pédiatrie</option>
                      <option value="Orthopédie">Orthopédie</option>
                      <option value="Gynécologie">Gynécologie</option>
                      <option value="Consultaion Générale">Consultaion Générale</option>
                      <option value="Andrologie">Andrologie</option>
                      <option value="Obstétrie">Obstétrie</option>
                      <option value="Gastrologie">Gastrologie</option>
                      <!-- Ajoutez d'autres options selon vos besoins -->
                    </select>
                  </div>
                  <div class="form-group">
                    <button type="submit" class="btn btn-primary btn-lg btn-block">
                      Continuer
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
