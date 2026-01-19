<?php
session_start();
require_once 'db_connect.php';
require_once 'Etudiant.php';
require_once 'fpdf.php'; // Inclusion de FPDF

if (!isset($_SESSION['matricule'])) {
    header("Location: ../index.php");
    exit();
}

$matricule = $_SESSION['matricule'];

// Récupérer les informations de l'étudiant
$database = new Database();
$db = $database->getConnection();
$stmt = $db->prepare("SELECT * FROM etudiant_infos WHERE matricule = :matricule");
$stmt->bindParam(':matricule', $matricule);
$stmt->execute();
$row = $stmt->fetch(PDO::FETCH_ASSOC);

if (!$row) {
    die('Étudiant non trouvé.');
}
?>

<!DOCTYPE html>
<html lang="fr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Carte Étudiant</title>
    <style>
        /* Styles identiques */
        body {
            font-family: 'Arial', sans-serif;
            background: linear-gradient(135deg, #A2C2E3, #F1A7C4);
            margin: 0;
            padding: 0;
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
            color: #333;
        }

        .carte-container {
            background: rgba(255, 255, 255, 0.9);
            padding: 40px;
            border-radius: 20px;
            box-shadow: 0px 15px 40px rgba(0, 0, 0, 0.1);
            width: 100%;
            max-width: 600px;
            text-align: center;
            display: flex;
            flex-direction: column;
            justify-content: center;
        }

        h2 {
            margin-bottom: 20px;
            font-size: 26px;
            font-weight: 600;
            color: #6B6B6B;
            letter-spacing: 1px;
        }

        .info {
            margin-bottom: 10px;
            font-size: 18px;
            color: #333;
        }

        .image {
            width: 150px;
            height: 150px;
            border-radius: 50%;
            margin-bottom: 20px;
        }

        .export-btn {
            background-color: #F1A7C4;
            color: white;
            padding: 10px 20px;
            border: none;
            border-radius: 25px;
            font-size: 16px;
            font-weight: bold;
            cursor: pointer;
            transition: all 0.3s ease;
            margin-top: 20px;
        }

        .export-btn:hover {
            background-color: #A2C2E3;
            transform: scale(1.05);
        }
    </style>
</head>
<body>

<div class="carte-container">
    <h2>Carte Étudiant</h2>
    <img src="photos/<?php echo htmlspecialchars($row['image_path']); ?>" alt="Photo de l'étudiant" class="image">
    <div class="info">Matricule: <?php echo htmlspecialchars($row['matricule']); ?></div>
    <div class="info">Nom: <?php echo htmlspecialchars($row['nom']); ?></div>
    <div class="info">Prénom: <?php echo htmlspecialchars($row['prenom']); ?></div>
    <div class="info">Classe: <?php echo htmlspecialchars($row['classe']); ?></div>
    <div class="info">Date de Naissance: <?php echo htmlspecialchars($row['date_naissance']); ?></div>
    <form action="generate_pdf.php" method="post">
        <input type="hidden" name="matricule" value="<?php echo htmlspecialchars($row['matricule']); ?>">
        <button type="submit" class="export-btn">Exporter en PDF</button>
    </form>
</div>

</body>
</html>
