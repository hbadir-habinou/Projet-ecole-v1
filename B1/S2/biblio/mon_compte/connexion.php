<!DOCTYPE html>
   <html lang="en">
   <head>
      <meta charset="UTF-8">
      <meta name="viewport" content="width=device-width, initial-scale=1.0">

      <!--=============== REMIXICONS ===============-->
      <link href="https://cdn.jsdelivr.net/npm/remixicon@2.5.0/fonts/remixicon.css" rel="stylesheet">

      <!--=============== CSS ===============-->
      <link rel="stylesheet" href="files_connexion/assets/css/styles.css">

      <title>Connexion</title>
   </head>
   <body>
      <div class="login">
         <img src="files_connexion/assets/img/books.jpg" alt="login image" class="login__img">
            <form action="php_connexion.php" method="post" class="login__form">
            <h1 class="login__title">Portail Client</h1>

            <div class="login__content">
               <div class="login__box">
                  <i class="ri-user-3-line login__icon"></i>

                  <div class="login__box-input">
                     <input type="email" required class="login__input" id="email"  name="email" placeholder=" ">
                     <label for="email" class="login__label">Email</label>
                  </div>
               </div>

               <div class="login__box">
                  <i class="ri-lock-2-line login__icon"></i>

                  <div class="login__box-input">
                     <input type="password" required class="login__input" id="password" name="password" placeholder=" ">
                     <label for="login-pass" class="login__label">Mot de passe</label>
                     <i class="ri-eye-off-line login__eye" id="login-eye"></i>
                  </div>
               </div>
            </div>

            <div class="login__check">
               <div class="login__check-group">
                  <input type="checkbox" class="login__check-input" id="login-check">
                  <label for="login-check" class="login__check-label">Se souvenir de moi</label>
               </div>

               <a href="#" class="login__forgot"></a>
            </div>

            <button type="submit" class="login__button">Se connecter</button>

            <p class="login__register">
               Vous n'avez pas de compte ?<a href="inscription.php"> S'inscrire</a>
            </p>
         </form>
      </div>
      
      <!--=============== MAIN JS ===============-->
      <script src="files_connexion/assets/js/main.js"></script>
   </body>
</html>