<?php
// Paramètres de connexion à la base de données
$servername = "localhost";
$username = "root";
$password = "";
$dbname = "hospital";

try {
  // Connexion à la base de données avec PDO
  $conn = new PDO("mysql:host=$servername;dbname=$dbname", $username, $password);
  // Configuration des options pour afficher les erreurs
  $conn->setAttribute(PDO::ATTR_ERRMODE, PDO::ERRMODE_EXCEPTION);
  
  // Récupération des données du formulaire
  $email = $_POST['email'];
  $password = $_POST['password'];
  
  // Requête SQL pour vérifier les informations de connexion
  $stmt = $conn->prepare("SELECT * FROM client WHERE email=:email AND password=:password");
  $stmt->bindParam(':email', $email);
  $stmt->bindParam(':password', $password);
  $stmt->execute();
  
  // Vérification si les informations sont correctes
  if ($stmt->rowCount() > 0) {
    // Redirection vers la page d'accueil
    header("Location: site_principal/index.html");
    exit();
  } else {
     header("Location: connexion_client.html");
     exit();
  }
} catch(PDOException $e) {
  echo "Échec de la connexion : " . $e->getMessage();
}

// Fermeture de la connexion à la base de données
$conn = null;
?>