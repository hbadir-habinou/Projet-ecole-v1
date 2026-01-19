using System;

namespace EquationTriangle
{
    class Program
    {
        static void Main(string[] args)
        {
            bool continuer = true;

            while (continuer)
            {
                // Si des arguments sont fournis, les traiter
                if (args.Length > 0)
                {
                    // Lire la ligne d'arguments et supprimer les espaces superflus
                    string input = string.Join(" ", args);
                    string[] coefficients = input.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                    // Vérifie que trois arguments sont fournis
                    if (coefficients.Length == 3 &&
                        double.TryParse(coefficients[0], out double a) &&
                        double.TryParse(coefficients[1], out double b) &&
                        double.TryParse(coefficients[2], out double c))
                    {
                        // Appelle la fonction pour résoudre l'équation
                        MathOperations.ResoudreEquationSecondDegre(a, b, c);

                        Console.WriteLine(" ");
                        Console.WriteLine(" ");

                        // Appelle la fonction pour calculer l'aire du triangle
                        MathOperations.CalculerAireTriangle(a, b, c);
                    }
                    else
                    {
                        Console.WriteLine("Veuillez entrer exactement trois valeurs numériques valides pour a, b et c.");
                    }
                }
                else
                {
                    Console.WriteLine("Veuillez entrer des valeurs pour a, b et c.");
                }

                // Demander à l'utilisateur s'il souhaite refaire un calcul
                Console.WriteLine("\nSouhaitez-vous refaire un calcul ? (0 pour OUI / 1 pour NON)");
                string choix = Console.ReadLine();

                if (choix == "0")
                {
                    Console.Clear();
                    // Permet à l'utilisateur d'entrer de nouvelles valeurs pour a, b et c
                    Console.WriteLine("Entrez les nouvelles valeurs pour a, b et c (séparées par des espaces) : ");
                    args = Console.ReadLine().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                }
                else
                {
                    continuer = false;
                    Console.WriteLine("Merci d'avoir utilisé le programme.");
                }
            }
        }
    }
}
