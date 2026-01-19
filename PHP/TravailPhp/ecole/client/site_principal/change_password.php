<?php
session_start();
require_once 'db_connect.php';

$error = "";

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $newPassword = $_POST['newPassword'];
    $matricule = $_SESSION['matricule'];

    // Vérifier que le nouveau mot de passe est valide
    if (strlen($newPassword) < 8) {
        $error = "Le mot de passe doit comporter au moins 8 caractères.";
    } else {
        // Mettre à jour le mot de passe dans la base de données
        $database = new Database();
        $db = $database->getConnection();
        $stmt = $db->prepare("UPDATE student_compte SET password = :newPassword WHERE matricule = :matricule");
        $stmt->bindParam(':newPassword', $newPassword);
        $stmt->bindParam(':matricule', $matricule);
        if ($stmt->execute()) {
            header("Location: carte.php");
            exit();
        } else {
            $error = "Erreur lors de la mise à jour du mot de passe.";
        }
    }
}
?>

<!DOCTYPE html>
<html lang="fr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Changer Mot de Passe</title>
    <style>
        /* Corps de la page */
        body {
            font-family: 'Arial', sans-serif;
            background: linear-gradient(135deg, #A2C2E3, #F1A7C4); /* Teintes douces */
            margin: 0;
            padding: 0;
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
            color: #333;
        }

        /* Conteneur du formulaire */
        .change-password-container {
            background: rgba(255, 255, 255, 0.9); /* Fond plus clair */
            padding: 40px;
            border-radius: 20px;
            box-shadow: 0px 15px 40px rgba(0, 0, 0, 0.1);
            width: 100%;
            max-width: 420px;
            text-align: center;
            display: flex;
            flex-direction: column;
            justify-content: center;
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
            border: 1px solid #cccccc;
            background-color: #fff;
            color: #333;
            font-size: 16px;
            transition: border 0.3s ease-in-out;
            box-sizing: border-box;
        }

        /* Effet de focus sur les champs */
        .input-field:focus {
            border-color: #F1A7C4; /* Rose doux */
            outline: none;
        }

        /* Style du bouton de changement */
        .change-password-btn {
            background-color: #F1A7C4; /* Rose doux */
            color: white;
            padding: 14px 25px;
            border: none;
            border-radius: 25px;
            cursor: pointer;
            font-size: 18px;
            font-weight: bold;
            transition: all 0.3s ease;
            width: 100%;
            margin-top: 20px;
        }

        /* Effet au survol du bouton */
        .change-password-btn:hover {
            background-color: #A2C2E3; /* Bleu clair */
            transform: scale(1.05);
        }

        /* Message d'erreur */
        .error-message {
            color: #ff0000;
            margin-top: 10px;
            font-size: 14px;
        }
    </style>
</head>
<body>

    <div class="change-password-container">
        <h2>Changer Votre Mot de Passe</h2>
        <form id="#" method="POST" action="change_password.php">
            <input type="password" id="newPassword" name="newPassword" class="input-field" placeholder="Entrez votre nouveau mot de passe" required>
            <button type="submit" class="change-password-btn">Changer le Mot de Passe</button>
            <div id="error-message" class="error-message"><?php echo $error; ?></div>
        </form>
    </div>

    <script>
        // Fonction de validation du formulaire de changement de mot de passe
        document.getElementById("changePasswordForm").addEventListener("submit", function(event) {
            event.preventDefault();

            const newPassword = document.getElementById("newPassword").value;
            const errorMessage = document.getElementById("error-message");

            // Validation simple
            if (newPassword === "") {
                errorMessage.textContent = "Veuillez entrer un nouveau mot de passe.";
            } else if (newPassword.length < 8) {
                errorMessage.textContent = "Le mot de passe doit comporter au moins 8 caractères.";
            } else {
                errorMessage.textContent = ""; // Pas d'erreur
                // Ici vous pouvez envoyer la requête au backend pour changer le mot de passe
                alert("Mot de passe changé avec succès !");
            }
        });
    </script>

</body>
</html>
