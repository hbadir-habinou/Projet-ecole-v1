<?php
require_once 'site_principal/Login.php';

$error = "";
if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $username = $_POST['username'];
    $password = $_POST['password'];

    $login = new Login($username, $password);
    $validationResult = $login->validate();
    if ($validationResult === true) {
        header("Location: site_principal/dashboard.php");
        exit();
    } else {
        $error = $validationResult;
    }
}
?>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Login Administrateur</title>
    <style>
        /* Dégradé pour l'arrière-plan */
        body {
            margin: 0;
            padding: 0;
            font-family: 'Arial', sans-serif;
            background: linear-gradient(145deg, #89f7fe, #66a6ff);
            height: 100vh;
            display: flex;
            justify-content: center;
            align-items: center;
            animation: bgFade 5s infinite alternate;
        }

        @keyframes bgFade {
            0% {
                background: linear-gradient(145deg, #89f7fe, #66a6ff);
            }
            100% {
                background: linear-gradient(145deg, #66a6ff, #89f7fe);
            }
        }

        /* Conteneur principal */
        .login-container {
            background: #ffffff;
            border-radius: 15px;
            box-shadow: 0 8px 20px rgba(0, 0, 0, 0.15);
            padding: 40px;
            width: 100%;
            max-width: 350px;
            text-align: center;
            position: relative;
        }

        .login-container h1 {
            font-size: 22px;
            color: #333333;
            margin-bottom: 30px;
            font-weight: bold;
        }

        /* Champs du formulaire */
        .input-group {
            position: relative;
            margin-bottom: 20px;
            max-width: 290px;
        }

        .input-group img {
            position: absolute;
            top: 50%;
            left: 15px;
            transform: translateY(-50%);
            width: 20px;
            opacity: 0.7;
        }

        .input-group input {
            width: 100%;
            padding: 12px 15px 12px 45px;
            border: 1px solid #cccccc;
            border-radius: 25px;
            font-size: 14px;
            outline: none;
            transition: border-color 0.3s, box-shadow 0.3s;
        }

        .input-group input:focus {
            border-color: #66a6ff;
            box-shadow: 0 0 8px rgba(102, 166, 255, 0.5);
        }

        /* Bouton de connexion */
        .login-btn {
            width: 250px;
            background: linear-gradient(145deg, #66a6ff, #89f7fe);
            color: white;
            border: none;
            padding: 12px;
            border-radius: 25px;
            font-size: 16px;
            cursor: pointer;
            font-weight: bold;
            transition: transform 0.2s, box-shadow 0.2s;
        }

        .login-btn:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 10px rgba(102, 166, 255, 0.5);
        }

        .login-btn img {
            width: 18px;
            vertical-align: middle;
            margin-right: 8px;
        }

        /* Footer (optionnel) */
        .footer {
            margin-top: 15px;
            font-size: 12px;
            color: #555555;
        }

        .footer a {
            color: #66a6ff;
            text-decoration: none;
            font-weight: bold;
        }

        .footer a:hover {
            text-decoration: underline;
        }

        /* Carte modale */
        .modal {
            display: none;
            position: fixed;
            z-index: 1;
            left: 0;
            top: 0;
            width: 100%;
            height: 100%;
            overflow: auto;
            background-color: rgb(0,0,0);
            background-color: rgba(0,0,0,0.4);
            padding-top: 60px;
        }

        .modal-content {
            background-color: #fefefe;
            margin: 5% auto;
            padding: 20px;
            border: 1px solid #888;
            width: 80%;
            max-width: 300px;
            border-radius: 10px;
            text-align: center;
        }

        .close {
            color: #aaa;
            float: right;
            font-size: 28px;
            font-weight: bold;
        }

        .close:hover,
        .close:focus {
            color: black;
            text-decoration: none;
            cursor: pointer;
        }
    </style>
</head>
<body>
    <div class="login-container">
        <h1>Connexion Administrateur</h1>
        <form method="POST" action="">
            <!-- Login -->
            <div class="input-group">
                <input type="text" name="username" id="username" placeholder="Login" required>
                <img src="site_principal/images/user.png" alt="Login">
            </div>

            <!-- Mot de passe -->
            <div class="input-group">
                <input type="password" name="password" id="password" placeholder="Mot de passe" required>
                <img src="site_principal/images/lock.png" alt="Mot de passe">
            </div>

            <!-- Bouton de connexion -->
            <button type="submit" class="login-btn">
                <img src="site_principal/images/send.png" alt="Connexion">
                Connexion
            </button>
        </form>
        <div class="footer">
            <p>Besoin d'aide ? <a href="#">Contactez-nous</a></p>
        </div>
    </div>

    <!-- Carte modale -->
    <div id="errorModal" class="modal">
        <div class="modal-content">
            <span class="close">&times;</span>
            <p id="errorMessage"></p>
        </div>
    </div>

    <script>
        // Afficher la carte modale si une erreur est présente
        window.onload = function() {
            const error = "<?php echo $error; ?>";
            if (error) {
                document.getElementById('errorMessage').innerText = error;
                document.getElementById('errorModal').style.display = "block";
            }
        }

        // Fermer la carte modale
        const modal = document.getElementById('errorModal');
        const span = document.getElementsByClassName("close")[0];

        span.onclick = function() {
            modal.style.display = "none";
        }

        window.onclick = function(event) {
            if (event.target == modal) {
                modal.style.display = "none";
            }
        }
    </script>
</body>
</html>
