<?php
require_once 'db_connect.php';
require_once 'Etudiant.php';

$database = new Database();
$db = $database->getConnection();
$etudiant = new Etudiant($db);

$error = "";
$id = isset($_GET['id']) ? $_GET['id'] : die('ID de l\'étudiant non fourni.');

// Récupérer les informations de l'étudiant
$stmt = $db->prepare("SELECT * FROM etudiant_infos WHERE id = :id");
$stmt->bindParam(':id', $id);
$stmt->execute();
$row = $stmt->fetch(PDO::FETCH_ASSOC);

if (!$row) {
    die('Étudiant non trouvé.');
}

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $matricule = $_POST['matricule'];
    $nom = $_POST['nom'];
    $prenom = $_POST['prenom'];
    $classe = $_POST['classe'];
    $email = $_POST['email'];
    $email_parent = $_POST['email_parent'];
    $date_naissance = $_POST['date_naissance'];
    $image_path = $_FILES['image']['name'];

    // Validation des champs
    if (empty($nom) || empty($prenom) || empty($classe) || empty($email) || empty($email_parent) || empty($date_naissance)) {
        $error = "Tous les champs sont obligatoires.";
    } elseif (strtotime($date_naissance) > strtotime('2011-12-31')) {
        $error = "La date de naissance ne doit pas être supérieure à 2011.";
    } else {
        // Mettre à jour les informations de l'étudiant
        $etudiant->matricule = $matricule;
        $etudiant->id = $id;
        $etudiant->nom = $nom;
        $etudiant->prenom = $prenom;
        $etudiant->classe = $classe;
        $etudiant->email = $email;
        $etudiant->email_parent = $email_parent;
        $etudiant->date_naissance = $date_naissance;

        if (!empty($image_path)) {
            $etudiant->image_path = $image_path;
            // Déplacer l'image téléchargée
            $target_dir = "photos/";
            $target_file = $target_dir . basename($image_path);
            if (!move_uploaded_file($_FILES['image']['tmp_name'], $target_file)) {
                $error = "Erreur lors du téléchargement de l'image.";
            }
        }

        if ($etudiant->update()) {
            header("Location: EtudiantListe.php");
            exit();
        } else {
            $error = "Erreur lors de la mise à jour de l'étudiant.";
        }
    }
}
?>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Modifier un Étudiant</title>
    <style>
        /* Corps principal avec le dégradé */
        body {
            margin: 0;
            font-family: 'Arial', sans-serif;
            background: linear-gradient(145deg, #89f7fe, #66a6ff);
            display: flex;
            height: 100vh;
            color: #333;
        }

        /* Navbar verticale */
        .sidebar {
            width: 250px;
            background: #ffffff;
            display: flex;
            flex-direction: column;
            align-items: center;
            box-shadow: 2px 0 10px rgba(0, 0, 0, 0.1);
        }

        .sidebar img.logo {
            margin-top: 20px;
            width: 80px;
            height: 80px;
        }

        .sidebar h2 {
            margin: 10px 0;
            font-size: 18px;
            font-weight: bold;
            color: #333;
        }

        .sidebar .menu {
            width: 100%;
            margin-top: 30px;
        }

        .menu-item {
            padding: 15px;
            text-align: left;
            display: flex;
            align-items: center;
            gap: 10px;
            color: #555;
            font-size: 16px;
            text-decoration: none;
            border-left: 4px solid transparent;
            transition: all 0.3s;
        }

        .menu-item img {
            width: 20px;
            height: 20px;
        }

        .menu-item.active {
            background: #f0f8ff;
            color: #333;
            border-left: 4px solid #66a6ff;
        }

        .menu-item:hover {
            background: #f0f8ff;
            border-left: 4px solid #66a6ff;
        }

        .menu-item.logout {
            margin-top: auto;
            color: #ff4d4d;
            border-left: 4px solid transparent;
        }

        /* Header horizontal */
        .header {
            flex: 1;
            display: flex;
            flex-direction: column;
            background: #ffffff;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
        }

        .header-top {
            padding: 15px 20px;
            display: flex;
            justify-content: space-between;
            align-items: center;
            background: #66a6ff;
            color: #ffffff;
        }

        /* Mise à jour du style du texte "Bienvenue, Administrateur" */
        .header-top span {
            font-size: 24px;
            font-weight: bold;
            color: #ffffff;
            text-shadow: 1px 1px 2px rgba(0, 0, 0, 0.3);
        }

        .header-top img {
            width: 24px;
            height: 24px;
        }

        /* Section principale */
        .main {
            flex: 1;
            display: flex;
            flex-direction: column;
            justify-content: center;
            align-items: center;
            padding: 20px;
        }

        .main form {
            width: 650px;
            max-width: 600px;
            background: #ffffff;
            padding: 20px;
            border-radius: 10px;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
            position: relative;
        }

        .main form h2 {
            margin-bottom: 20px;
            font-size: 24px;
            color: #333;
        }

        .main form .form-group {
            margin-bottom: 15px;
        }

        .main form .form-group label {
            display: block;
            margin-bottom: 5px;
            font-size: 16px;
            color: #333;
        }

        .main form .form-group input,
        .main form .form-group select {
            width: 550px;
            padding: 10px;
            border: 1px solid #cccccc;
            border-radius: 5px;
            font-size: 16px;
        }

        .main form .form-group img {
            width: 100px;
            height: 100px;
            border-radius: 50%;
            margin-top: 10px;
        }

        .main form .form-group button {
            background: linear-gradient(145deg, #66a6ff, #89f7fe);
            color: #ffffff;
            border: none;
            padding: 10px 20px;
            border-radius: 25px;
            font-size: 16px;
            font-weight: bold;
            cursor: pointer;
            transition: transform 0.3s, box-shadow 0.3s;
        }

        .main form .form-group button:hover {
            transform: translateY(-3px);
            box-shadow: 0 5px 15px rgba(102, 166, 255, 0.5);
        }

        .main form .error {
            color: #ff4d4d;
            margin-bottom: 15px;
        }
    </style>
</head>
<body>
    <!-- Navbar verticale -->
    <div class="sidebar">
        <img src="/admin/site_principal/images/dashboard.png" alt="Logo" class="logo">
        <h2>Mon Site</h2>
        <div class="menu">
            <a href="/admin/site_principal/dashboard.php" class="menu-item">
                <img src="/admin/site_principal/images/dashboard.png" alt="Dashboard">
                Dashboard
            </a>
            <a href="/admin/site_principal/EtudiantListe.php" class="menu-item active">
                <img src="/admin/site_principal/images/user.png" alt="Étudiant">
                Étudiant
            </a>
            <a href="/admin/site_principal/Finance.php" class="menu-item">
                <img src="/admin/site_principal/images/money.png" alt="Finance">
                Finance
            </a>
            <a href="/admin/site_principal/logout.php" class="menu-item logout">
                <img src="/admin/site_principal/images/lock.png" alt="Déconnexion">
                Se déconnecter
            </a>
        </div>
    </div>

    <!-- Contenu principal -->
    <div class="header">
        <!-- Header horizontal -->
        <div class="header-top">
            <span>Bienvenue, Administrateur</span>
            <img src="/admin/site_principal/images/user.png" alt="Profil">
        </div>
        <!-- Section principale -->
        <div class="main">
            <form method="POST" enctype="multipart/form-data">
                <h2>Modifier un Étudiant</h2>
                <?php if ($error): ?>
                    <div class="error">
                        <p><?php echo $error; ?></p>
                    </div>
                <?php endif; ?>
                <div class="form-group">
                    <label for="matricule">Matricule</label>
                    <input type="text" id="matricule" name="matricule" value="<?php echo htmlspecialchars($row['matricule']); ?>" readonly>
                </div>
                <div class="form-group">
                    <label for="nom">Nom</label>
                    <input type="text" id="nom" name="nom" value="<?php echo htmlspecialchars($row['nom']); ?>" required>
                </div>
                <div class="form-group">
                    <label for="prenom">Prénom</label>
                    <input type="text" id="prenom" name="prenom" value="<?php echo htmlspecialchars($row['prenom']); ?>" required>
                </div>
                <div class="form-group">
                    <label for="classe">Classe</label>
                    <select id="classe" name="classe" required>
                        <option value="B1" <?php if ($row['classe'] === 'B1') echo 'selected'; ?>>B1</option>
                        <option value="B2" <?php if ($row['classe'] === 'B2') echo 'selected'; ?>>B2</option>
                        <option value="B3" <?php if ($row['classe'] === 'B3') echo 'selected'; ?>>B3</option>
                        <!-- Ajoute d'autres classes si nécessaire -->
                    </select>
                </div>
                <div class="form-group">
                    <label for="email">Email</label>
                    <input type="email" id="email" name="email" value="<?php echo htmlspecialchars($row['email']); ?>" required>
                </div>
                <div class="form-group">
                    <label for="email_parent">Email Parent</label>
                    <input type="email" id="email_parent" name="email_parent" value="<?php echo htmlspecialchars($row['email_parent']); ?>" required>
                </div>
                <div class="form-group">
                    <label for="date_naissance">Date de Naissance</label>
                    <input type="date" id="date_naissance" name="date_naissance" value="<?php echo htmlspecialchars($row['date_naissance']); ?>" required>
                </div>
                <div class="form-group">
                    <label for="image">Image</label>
                    <input type="file" id="image" name="image" accept="image/*">
                    <img id="imagePreview" src="/admin/site_principal/photos/<?php echo htmlspecialchars($row['image_path']); ?>" alt="Image Preview">
                </div>
                <div class="form-group">
                    <button type="submit">Modifier Étudiant</button>
                    <button type="button" onclick="window.location.href='/admin/site_principal/EtudiantListe.php'">Annuler</button>
                </div>
            </form>
        </div>
    </div>

    <script>
        // Afficher l'image sélectionnée
        document.getElementById('image').addEventListener('change', function(event) {
            const [file] = event.target.files;
            if (file) {
                document.getElementById('imagePreview').src = URL.createObjectURL(file);
            }
        });
    </script>
</body>
</html>
