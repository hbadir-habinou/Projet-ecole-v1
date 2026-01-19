using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquationTriangle
{
    public static class MathOperations
    {
        public static void ResoudreEquationSecondDegre(double a, double b, double c)
        {
            // Titre de la fonction
            Console.WriteLine("****************************************");
            Console.WriteLine("* Résolution des équations du type     *");
            Console.WriteLine("*          aX² + bX + c = 0            *");
            Console.WriteLine("****************************************");
            Console.WriteLine(); // Ligne vide pour aérer l'affichage

            // Vérification de la valeur de a
            if (a == 0)
            {
                Console.WriteLine("Ce n'est pas une équation du 2ème degré.");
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
        }

        public static void CalculerAireTriangle(double a, double b, double c)
        {
            // Titre de la fonction
            Console.WriteLine("****************************************");
            Console.WriteLine("*  CALCUL DE L'AIRE D'UN TRIANGLE      *");
            Console.WriteLine("*     AVEC LA FORMULE DE HÉRON         *");
            Console.WriteLine("****************************************");
            Console.WriteLine(); // Ligne vide pour aérer l'affichage

            // Vérification des valeurs
            if (a <= 0 || b <= 0 || c <= 0)
            {
                Console.WriteLine("Les longueurs des côtés doivent être des nombres positifs et supérieurs à zéro.");
                return;
            }

            // Vérification si les longueurs peuvent former un triangle
            if (a + b <= c || a + c <= b || b + c <= a)
            {
                Console.WriteLine("Les longueurs données ne peuvent pas former un triangle.");
                return;
            }

            // Calcul du semi-périmètre
            double s = (a + b + c) / 2;

            // Calcul de l'aire avec la formule de Héron
            double aire = Math.Sqrt(s * (s - a) * (s - b) * (s - c));

            // Affichage du résultat
            Console.WriteLine($"L'aire du triangle avec des côtés de longueurs {a}, {b} et {c} est : {aire} unités carrées.");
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
    }
}

