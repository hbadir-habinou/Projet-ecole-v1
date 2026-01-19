using System.IO;
using System;

namespace EquationGraphique
{
    public static class Functions
    {
        // Fonction pour générer un fichier CSV avec des coefficients aléatoires
        public static bool GenerateCsvFile(int numberOfLines, int min, int max)
        {
            try
            {
                Random random = new Random();

                // Chemin vers le dossier Téléchargements
                string downloadsPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads";
                string filePath = Path.Combine(downloadsPath, "equations.csv");

                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    writer.WriteLine("a;b;c");

                    for (int i = 0; i < numberOfLines; i++)
                    {
                        int a = random.Next(min, max + 1);
                        int b = random.Next(min, max + 1);
                        int c = random.Next(min, max + 1);

                        writer.WriteLine($"{a};{b};{c}");
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur : {ex.Message}");
                return false;
            }
        }

        // Fonction pour résoudre les équations du fichier CSV et générer le fichier de résultats
        public static bool ResoudreEquationsDepuisCSV(string filePath)
        {
            try
            {
                // Chemin vers le fichier de résultats dans Téléchargements
                string downloadsPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads";
                string resultFilePath = Path.Combine(downloadsPath, "result.csv");

                using (StreamReader reader = new StreamReader(filePath))
                using (StreamWriter writer = new StreamWriter(resultFilePath))
                {
                    writer.WriteLine("a;b;c;solution1;solution2");

                    reader.ReadLine(); // Ignorer l'en-tête

                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        var values = line.Split(';');
                        if (values.Length < 3) continue;

                        if (double.TryParse(values[0], out double a) &&
                            double.TryParse(values[1], out double b) &&
                            double.TryParse(values[2], out double c))
                        {
                            // Calculer les solutions
                            var (sol1Str, sol2Str) = ResoudreEquation(a, b, c);

                            writer.WriteLine($"{a};{b};{c};{sol1Str};{sol2Str}");
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur : {ex.Message}");
                return false;
            }
        }

        // Méthode pour résoudre une équation du second degré
        private static (string, string) ResoudreEquation(double a, double b, double c)
        {
            double delta = (b * b) - (4 * a * c);

            if (delta > 0) // Deux solutions réelles
            {
                double sol1 = (-b + Math.Sqrt(delta)) / (2 * a);
                double sol2 = (-b - Math.Sqrt(delta)) / (2 * a);
                return (FormatSolution(sol1), FormatSolution(sol2));
            }
            else if (delta == 0) // Une solution réelle
            {
                double sol = -b / (2 * a);
                return (FormatSolution(sol), ""); // Deuxième solution vide
            }
            else // Deux solutions complexes
            {
                double realPart = -b / (2 * a);
                double imaginaryPart = Math.Sqrt(-delta) / (2 * a);
                return (FormatSolution(realPart, imaginaryPart, true), FormatSolution(realPart, imaginaryPart, false));
            }
        }

        // Méthode pour formater la solution
        private static string FormatSolution(double real, double imaginary = 0, bool isFirst = true)
        {
            if (imaginary == 0)
                return Math.Round(real, 2).ToString();
            else
            {
                string realPart = Math.Round(real, 2).ToString();
                string imaginaryPart = Math.Round(Math.Abs(imaginary), 2) == 1 ? "i" : $"{Math.Round(Math.Abs(imaginary), 2)}i";
                return $"{realPart}{(imaginary > 0 && isFirst ? "+" : "-")}{imaginaryPart}";
            }
        }
    }
}