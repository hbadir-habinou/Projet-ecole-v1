<!DOCTYPE html>
   <html lang="en">
   <head>
      <meta charset="UTF-8">
      <meta name="viewport" content="width=device-width, initial-scale=1.0">

      <!--=============== REMIXICONS ===============-->
      <link href="https://cdn.jsdelivr.net/npm/remixicon@2.5.0/fonts/remixicon.css" rel="stylesheet">

      <!--=============== CSS ===============-->
      <link rel="stylesheet" href="files_inscription/assets/css/styles.css">
      

      <title>Inscription</title>
   </head>
   <body>
      <div class="loader"></div>
      <div class="login">
         <img src="files_inscription/assets/img/books.jpg" alt="login image" class="login__img">

         <form action="php_inscription.php" method="post" class="login__form">
            <h1 class="login__title">Créer un compte </h1>

            <div class="login__content">
               <div class="login__box">
                  <i class="ri-user-3-line login__icon"></i>

                  <div class="login__box-input">
                     <input type="email" required class="login__input" id="email" name="email" placeholder=" ">
                     <label for="email" class="login__label">Email</label>
                  </div>
               </div>

               <div class="login__box">
                  <i class="ri-lock-2-line login__icon"></i>

                  <div class="login__box-input">
                     <input type="password" required class="login__input" id="password" name="password" placeholder=" ">
                     <label for="password" class="login__label">Mot de passe</label>
                     <i class="ri-eye-off-line login__eye" id="login-eye"></i>
                  </div>
               </div>
            </div>

            <div class="login__check">
               

               <a href="#" class="login__forgot"></a>
            </div>

            <button type="submit" class="login__button">S'inscrire</button>
                        <p class="login__register">
               Vous avez un compte ?<a href="connexion.php"> Se Connecter</a>
            </p>

            
         </form>
      </div>
      
      <!--=============== MAIN JS ===============-->
      <script src="files_inscription/assets/js/main.js"></script>
   </body>
</html>