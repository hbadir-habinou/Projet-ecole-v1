Description du Projet : Plateforme de Gestion des Étudiants

Ce projet est une plateforme web de gestion des étudiants conçue pour simplifier et optimiser les processus académiques et administratifs au sein des établissements d'enseignement supérieur. Elle permet de gérer les informations des étudiants, les notes, les cours, et facilite la communication entre les enseignants, les étudiants et l'administration.

### Étapes pour configurer et lancer le projet :

1. **Création de la Base de Données :**
   - Créez une base de données MySQL nommée `ecole`.
   - Importez le fichier SQL fourni (`ecole.sql`) dans cette base de données. Ce fichier contient la structure de la base de données ainsi que des données de test.

2. **Configuration de la Connexion à la Base de Données :**
   - Ouvrez le fichier de configuration de la base de données (généralement situé dans `config/database.php` ou un fichier similaire).
   - Modifiez les informations de connexion pour correspondre à votre environnement MySQL :
     ```php
     define('DB_HOST', 'localhost'); // Hôte de la base de données
     define('DB_NAME', 'ecole');     // Nom de la base de données
     define('DB_USER', 'root');      // Nom d'utilisateur MySQL
     define('DB_PASS', '');          // Mot de passe MySQL
     ```

3. **Lancement du Projet :**
   - Placez les fichiers du projet dans le répertoire de votre serveur web (par exemple, `htdocs` pour XAMPP ou `www` pour WAMP).
   - Démarrez votre serveur web (Apache) et MySQL via XAMPP, WAMP, ou un autre outil similaire.
   - Accédez à la plateforme via un navigateur web en entrant l'URL suivante :
     ```
     http://localhost/ecole2/
     ```

4. **Connexion à la Plateforme :**
   - Utilisez les identifiants suivants pour vous connecter en tant qu'administrateur :
     - **Nom d'utilisateur :** `admin`
     - **Mot de passe :** `admin1234`

5. **Fonctionnalités de la Plateforme :**
   - **Gestion des Étudiants :** Ajouter, modifier, supprimer et consulter les informations des étudiants.
   - **Gestion des Notes :** Saisir et consulter les notes des étudiants par matière.
   - **Gestion des Cours :** Ajouter et gérer les cours, les emplois du temps et les inscriptions.
   - **Communication :** Messagerie intégrée pour faciliter la communication entre les enseignants et les étudiants.

### Remarques :
- Assurez-vous que PHP et MySQL sont correctement installés et configurés sur votre machine.
- Le fichier SQL (`ecole.sql`) contient des données de test pour vous permettre de tester les fonctionnalités de la plateforme.
- Vous pouvez modifier les identifiants par défaut après la première connexion pour des raisons de sécurité.

Pour toute question ou problème, n'hésitez pas à me contacter.

Cordialement,
Abdouramane Issa