<?php
session_start();
require_once 'site_principal/db_connect.php';
require_once 'site_principal/Etudiant.php';

$error = "";

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $matricule = $_POST['matricule'];
    $password = $_POST['password'];

    // Connexion à la base de données
    $database = new Database();
    $db = $database->getConnection();

    // Vérification des informations
    $stmt = $db->prepare("SELECT * FROM student_compte WHERE matricule = :matricule");
    $stmt->bindParam(':matricule', $matricule);
    $stmt->execute();
    $row = $stmt->fetch(PDO::FETCH_ASSOC);

    if ($row) {
        // Si le mot de passe correspond au matricule
        if ($password === $row['matricule']) {
            header("Location: site_principal/change_password.php"); // Redirige pour changer le mot de passe
            exit();
        } elseif ($password === $row['password']) {
            // Si le mot de passe correspond et est différent du matricule
            header("Location: site_principal/carte.php"); // Redirige vers la carte
            exit();
        } else {
            // Si le mot de passe est incorrect
            $error = "Matricule ou mot de passe incorrect.";
        }
    } else {
        $error = "Matricule ou mot de passe incorrect.";
    }
}
?>

<!DOCTYPE html>
<html lang="fr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Login Étudiant</title>
    <style>
          /* Corps de la page */
          body {
            font-family: 'Arial', sans-serif;
            background: linear-gradient(135deg, #A2C2E3, #F1A7C4); /* Teintes plus claires et équilibrées */
            margin: 0;
            padding: 0;
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
            color: #333;
        }

        /* Conteneur du formulaire */
        .login-container {
            background: rgba(255, 255, 255, 0.9); /* Fond plus clair */
            padding: 40px;
            border-radius: 20px;
            box-shadow: 0px 15px 40px rgba(0, 0, 0, 0.1);
            width: 100%;
            max-width: 420px;
            text-align: center;
            display: flex;
            flex-direction: column;
            justify-content: space-between;
        }

        /* Titre */
        h2 {
            margin-bottom: 20px;
            font-size: 26px;
            font-weight: 600;
            color: #6B6B6B; /* Gris doux */
            letter-spacing: 1px;
        }

        /* Style des champs de saisie */
        .input-field {
            width: 100%;
            padding: 12px;
            margin: 10px 0;
            border-radius: 10px;
            border: 1px solid #ccc;
            background-color: #fff;
            color: #333;
            font-size: 16px;
            transition: border 0.3s ease-in-out;
            box-sizing: border-box; /* Ajouté pour prendre en compte les bordures dans le calcul de la largeur */
        }

        /* Ajout de padding intérieur pour éloigner les champs des bords */
        .input-field {
            padding-left: 20px; /* Ajout du padding gauche */
            padding-right: 20px; /* Ajout du padding droit */
        }

        /* Effet de focus sur les champs */
        .input-field:focus {
            border-color: #F1A7C4; /* Rose doux */
            outline: none;
        }

        /* Style du bouton de connexion */
        .login-btn {
            background-color: #F1A7C4; /* Rose doux */
            color: white;
            padding: 14px 25px;
            border: none;
            border-radius: 25px;
            cursor: pointer;
            font-size: 18px;
            transition: all 0.3s ease;
            width: 100%;
            margin-top: 20px;
        }

        /* Effet au survol du bouton */
        .login-btn:hover {
            background-color: #A2C2E3; /* Bleu clair */
            transform: scale(1.05);
        }

        /* Message d'erreur */
        .error-message {
            color: #ff0000;
            margin-top: 10px;
            font-size: 14px;
        }

        /* Message d'instructions au survol du champ password */
        .password-info {
            color: #F1A7C4;
            font-size: 14px;
            display: none;
            margin-top: 5px;
        }

        .input-field:hover + .password-info {
            display: block;
        }
    </style>
</head>
<body>
    <div class="login-container">
        <h2>Connexion Étudiant</h2>
        <form method="POST" action="index.php">
            <input type="text" id="matricule" name="matricule" class="input-field" placeholder="Matricule" required>
            <input type="password" id="password" name="password" class="input-field" placeholder="Mot de passe" required>
            <button type="submit" class="login-btn">Se connecter</button>
            <div id="error-message" class="error-message"><?php echo $error; ?></div>
        </form>
    </div>
</body>
</html>