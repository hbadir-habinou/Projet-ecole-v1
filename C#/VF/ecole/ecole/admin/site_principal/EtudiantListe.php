<?php
require_once 'db_connect.php';
require_once 'Etudiant.php';

$database = new Database();
$db = $database->getConnection();
$etudiant = new Etudiant($db);

$stmt = $etudiant->read();
$num = $stmt->rowCount();
?>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Liste des Étudiants</title>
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
            padding: 20px;
            overflow-y: auto;
        }

        .main table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
        }

        .main table th, .main table td {
            border: 1px solid #ddd;
            padding: 12px;
            text-align: center;
        }

        .main table th {
            background-color: #66a6ff;
            color: #ffffff;
        }

        .main table img {
            width: 50px;
            height: 50px;
            border-radius: 50%;
        }

        .main button {
            background: linear-gradient(145deg, #66a6ff, #89f7fe);
            color: #ffffff;
            border: none;
            padding: 10px 20px;
            border-radius: 25px;
            font-size: 16px;
            font-weight: bold;
            cursor: pointer;
            transition: transform 0.3s, box-shadow 0.3s;
            margin-bottom: 10px;
        }

        .main button:hover {
            transform: translateY(-3px);
            box-shadow: 0 5px 15px rgba(102, 166, 255, 0.5);
        }

        .main .btn-add {
            background: linear-gradient(145deg, #66a6ff, #89f7fe);
            width: 300px;
        }

        .main .btn-edit {
            background: linear-gradient(145deg, #4caf50, #81c784);
        }

        .main .btn-delete {
            background: linear-gradient(145deg, #f44336, #e57373);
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
            <button class="btn-add" onclick="window.location.href='/admin/site_principal/ajouter_etudiant.php'">
                Ajouter un Étudiant
            </button>
            <table>
                <tr>
                    <th>ID</th>
                    <th>Matricule</th>
                    <th>Image</th>
                    <th>Nom</th>
                    <th>Prénom</th>
                    <th>Classe</th>
                    <th>Email</th>
                    <th>Email Parent</th>
                    <th>Date de Naissance</th>
                    <th>Actions</th>
                </tr>
                <?php
                if($num > 0){
                    while ($row = $stmt->fetch(PDO::FETCH_ASSOC)){
                        extract($row);
                        echo "<tr>";
                        echo "<td>{$id}</td>";
                        echo "<td>{$matricule}</td>";
                        echo "<td><img src='/admin/site_principal/photos/{$image_path}' alt='Photo'></td>";
                        echo "<td>{$nom}</td>";
                        echo "<td>{$prenom}</td>";
                        echo "<td>{$classe}</td>";
                        echo "<td>{$email}</td>";
                        echo "<td>{$email_parent}</td>";
                        echo "<td>{$date_naissance}</td>";
                        echo "<td>";
                        echo "<button class='btn-edit' onclick=\"window.location.href='/admin/site_principal/modifier_etudiant.php?id={$id}'\">Modifier</button>";
                        echo "<button class='btn-delete' onclick=\"if(confirm('Êtes-vous sûr de vouloir supprimer cet étudiant?')){window.location.href='/admin/site_principal/supprimer_etudiant.php?id={$id}'}\">Supprimer</button>";
                        echo "</td>";
                        echo "</tr>";
                    }
                }
                ?>
            </table>
        </div>
    </div>
</body>
</html>
