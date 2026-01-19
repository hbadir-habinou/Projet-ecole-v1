<?php 
var_dump($_POST); 
?>
<!DOCTYPE html>
<html lang="en">

<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Document</title>
    <link rel="stylesheet" href="signin.css">
</head>

<body>
    <nav>
        <a href="index.php" class="menu">Accueil</a>
        <a href="signin.php" class="menu">Connexion</a>
    </nav>
    <form action="signin.php" class="form">
        <div class="input-zone">
            <label for="" class="title">Login</label>
            <input type="text" class="input" name="login">
        </div>
        <div class="input-zone">
            <label for="" class="title">Mot de passe</label>
            <input type="text" class="input"name="password">
        </div>
        <div class="bzone">
            <button type="reset">Annuler</button>
            <button type="submit" class="button">Confirmer</button>
        </div>
    </form>
</body>

</html>