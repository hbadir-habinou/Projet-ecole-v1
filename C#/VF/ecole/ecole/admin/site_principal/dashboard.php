<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Dashboard</title>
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

        .main img.sticker {
            width: 200px; /* Ajuste cette valeur selon tes besoins */
            height: 200px; /* Ajuste cette valeur selon tes besoins */
            margin-bottom: 20px;
        }

        .main h1 {
            font-size: 28px;
            margin-bottom: 15px;
            color: #333;
        }

        .main p {
            font-size: 18px;
            color: #555;
            margin-bottom: 30px;
            text-align: center;
        }

        .main button {
            background: linear-gradient(145deg, #66a6ff, #89f7fe);
            color: #ffffff;
            border: none;
            padding: 12px 25px;
            border-radius: 25px;
            font-size: 16px;
            font-weight: bold;
            cursor: pointer;
            transition: transform 0.3s, box-shadow 0.3s;
        }

        .main button:hover {
            transform: translateY(-3px);
            box-shadow: 0 5px 15px rgba(102, 166, 255, 0.5);
        }
    </style>
</head>
<body>
    <!-- Navbar verticale -->
    <div class="sidebar">
        <img src="/admin/site_principal/images/dashboard.png" alt="Logo" class="logo">
        <h2>Mon Site</h2>
        <div class="menu">
            <a href="/admin/site_principal/dashboard.php" class="menu-item active">
                <img src="/admin/site_principal/images/dashboard.png" alt="Dashboard">
                Dashboard
            </a>
            <a href="/admin/site_principal/EtudiantListe.php" class="menu-item">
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
            <img src="/admin/site_principal/images/emoji.png" alt="Sticker" class="sticker">
            <h1>Bienvenue sur le Dashboard</h1>
            <p>
                Gérez facilement vos étudiants et finances avec notre interface intuitive.
            </p>
            <button onclick="window.location.href='/admin/site_principal/EtudiantListe.php'">
                Gérer les Étudiants
            </button>
        </div>
    </div>
</body>
</html>
