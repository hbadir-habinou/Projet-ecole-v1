using System;

namespace EquationTriangle
{
    internal class MathOperations
    {
        public static void ResoudreEquationSecondDegre()
        {
            // Titre de la fonction
            Console.WriteLine("****************************************");
            Console.WriteLine("* Résolution des équations du type     *");
            Console.WriteLine("*          aX² + bX + c = 0           *");
            Console.WriteLine("****************************************");
            Console.WriteLine(); // Ligne vide pour aérer l'affichage

            Console.WriteLine("Entrez les valeurs de a, b et c :");

            // Lecture de l'entrée et suppression des espaces superflus
            string input = Console.ReadLine();
            string[] coefficients = input.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            if (coefficients.Length != 3)
            {
                Console.WriteLine("Vous devez entrer exactement trois valeurs.");
                RetourMenu();
                return;
            }

            // Conversion des entrées en double
            if (!double.TryParse(coefficients[0], out double a) ||
                !double.TryParse(coefficients[1], out double b) ||
                !double.TryParse(coefficients[2], out double c))
            {
                Console.WriteLine("Les valeurs doivent être des nombres valides.");
                RetourMenu();
                return;
            }

            // Si a == 0, c'est une équation du 1er degré
            if (a == 0)
            {
                Console.WriteLine("Ce n'est pas une équation du 2ème degré. Voulez-vous résoudre une équation du 1er degré ? (oui/non)");
                string reponse = Console.ReadLine().ToLower();
                if (reponse == "oui")
                {
                    // Résolution de l'équation du 1er degré bx + c = 0
                    if (b == 0)
                    {
                        Console.WriteLine(c == 0 ? "Infinité de solutions." : "Pas de solution.");
                    }
                    else
                    {
                        double solution = -c / b;
                        Console.WriteLine($"La solution de l'équation {b}x + {c} = 0 est : x = {solution}");
                    }
                }
                RetourMenu();
                return;
            }

            // Affichage de l'équation
            Console.WriteLine($"L'équation est : {a}x² + {b}x + {c} = 0");

            // Calcul du discriminant
            double delta = b * b - 4 * a * c;

            // Solutions en fonction de delta
            if (delta > 0)
            {
                // Deux solutions réelles distinctes
                double sqrtDelta = Math.Sqrt(delta);
                double x1 = (-b + sqrtDelta) / (2 * a);
                double x2 = (-b - sqrtDelta) / (2 * a);
                Console.WriteLine($"Deux solutions réelles : x1 = {Simplifier(x1)}, x2 = {Simplifier(x2)}");
            }
            else if (delta == 0)
            {
                // Une solution réelle double
                double x = -b / (2 * a);
                Console.WriteLine($"Une solution réelle double : x = {Simplifier(x)}");
            }
            else
            {
                // Deux solutions complexes
                double realPart = -b / (2 * a);
                double imaginaryPart = Math.Sqrt(-delta) / (2 * a);
                string solution1 = $"{AfficherPartieReelle(realPart)}{AfficherPartieImaginaire(imaginaryPart)}i";
                string solution2 = $"{AfficherPartieReelle(realPart)}-{AfficherPartieImaginaire(imaginaryPart)}i";
                Console.WriteLine($"Deux solutions complexes : x1 = {solution1}, x2 = {solution2}");
            }

            // Redirection vers le menu d'accueil
            RetourMenu();
        }

        // Fonction pour simplifier l'affichage des nombres
        private static string Simplifier(double nombre)
        {
            return nombre == 0 ? "0" : nombre.ToString("G");
        }

        // Fonction pour afficher la partie réelle (en respectant les restrictions)
        private static string AfficherPartieReelle(double partieReelle)
        {
            if (partieReelle == 0) return "";
            return partieReelle == 1 ? "" : partieReelle == -1 ? "-" : partieReelle.ToString();
        }

        // Fonction pour afficher la partie imaginaire (en respectant les restrictions)
        private static string AfficherPartieImaginaire(double partieImaginaire)
        {
            if (partieImaginaire == 0) return "";
            return partieImaginaire == 1 ? "+" : partieImaginaire == -1 ? "-" : $"+{partieImaginaire}";
        }

        // Fonction pour retourner au menu d'accueil
        private static void RetourMenu()
        {
            Console.WriteLine(); // Ligne vide pour aérer l'affichage
            Console.WriteLine("Appuyez sur une touche pour revenir au menu d'accueil...");
            Console.ReadKey(); // Attendre que l'utilisateur appuie sur une touche
        }


        // Fonction  pour calculer l'aire d'un triangle (à compléter plus tard)
        public static void CalculerAireTriangle()
        {
            // Titre de la fonction
            Console.WriteLine("****************************************");
            Console.WriteLine("* CALCUL DE L'AIRE D'UN TRIANGLE       *");
            Console.WriteLine("*  AVEC LA FORMULE DE HÉRON            *");
            Console.WriteLine("****************************************");
            Console.WriteLine(); // Ligne vide pour aérer l'affichage

            Console.WriteLine("Entrez les longueurs des côtés a, b et c :");

            // Lecture de l'entrée et suppression des espaces superflus
            string input = Console.ReadLine();
            string[] cotes = input.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            if (cotes.Length != 3)
            {
                Console.WriteLine("Vous devez entrer exactement trois valeurs.");
                RetourMenu(); // Redirige vers le menu d'accueil
                return;
            }

            // Conversion des entrées en double
            if (!double.TryParse(cotes[0], out double a) ||
                !double.TryParse(cotes[1], out double b) ||
                !double.TryParse(cotes[2], out double c))
            {
                Console.WriteLine("Les valeurs doivent être des nombres valides.");
                RetourMenu(); // Redirige vers le menu d'accueil
                return;
            }

            // Vérification des valeurs
            if (a <= 0 || b <= 0 || c <= 0)
            {
                Console.WriteLine("Les longueurs des côtés doivent être des nombres positifs et supérieurs à zéro.");
                RetourMenu(); // Redirige vers le menu d'accueil
                return;
            }

            // Vérification si les longueurs peuvent former un triangle
            if (a + b <= c || a + c <= b || b + c <= a)
            {
                Console.WriteLine("Les longueurs données ne peuvent pas former un triangle.");
                RetourMenu(); // Redirige vers le menu d'accueil
                return;
            }

            // Calcul du semi-périmètre
            double s = (a + b + c) / 2;

            // Calcul de l'aire avec la formule de Héron
            double aire = Math.Sqrt(s * (s - a) * (s - b) * (s - c));

            // Affichage du résultat
            Console.WriteLine($"L'aire du triangle avec des côtés de longueurs {a}, {b} et {c} est : {aire} unités carrées.");

            // Redirection vers le menu d'accueil
            RetourMenu();
        }

    }
}
