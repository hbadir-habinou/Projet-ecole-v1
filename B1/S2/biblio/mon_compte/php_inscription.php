<?php
// Paramètres de connexion à la base de données
$servername = "localhost";
$username = "root";
$password = "";
$dbname = "biblio";

try {
  // Connexion à la base de données avec PDO
  $conn = new PDO("mysql:host=$servername;dbname=$dbname", $username, $password);
  // Configuration des options pour afficher les erreurs
  $conn->setAttribute(PDO::ATTR_ERRMODE, PDO::ERRMODE_EXCEPTION);
  
  // Récupération des données du formulaire
  $email = $_POST['email'];
  $password = $_POST['password'];
  
  // Requête SQL pour insérer un nouvel utilisateur
  $stmt = $conn->prepare("INSERT INTO compte_client (email, password) VALUES (:email, :password)");
  $stmt->bindParam(':email', $email);
  $stmt->bindParam(':password', $password);
  $stmt->execute();
  
  // Redirection vers la page de connexion en cas de succès de l'inscription
  header("Location: connexion.php");
  exit();

} catch(PDOException $e) {
  // En cas d'erreur, recharge la page d'inscription
  header("Location: inscription.php");
  exit();
}

// Fermeture de la connexion à la base de données
$conn = null;
?>