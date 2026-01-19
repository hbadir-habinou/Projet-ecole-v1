using System;
using System.IO;
using System.Numerics;

class EquationSolver
{
    static void Main(string[] args)
    {
        // Chemin du fichier liste.csv
        string csvPath = @"E:\KEYCE\BACHELOR2\C#\projet\EquationExcel\csv_produit\liste.csv";
        string resultPath = @"E:\KEYCE\BACHELOR2\C#\projet\EquationExcel\csv_produit\result.csv";

        // Supprimer result.csv s'il existe déjà
        if (File.Exists(resultPath))
        {
            File.Delete(resultPath);
        }

        try
        {
            using (StreamReader reader = new StreamReader(csvPath))
            using (StreamWriter writer = new StreamWriter(resultPath))
            {
                // Écrire l'en-tête dans result.csv
                writer.WriteLine("a;b;c;Solution1;Solution2");

                // Ignorer l'en-tête de liste.csv
                reader.ReadLine();

                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] coefficients = line.Split(';');
                    if (coefficients.Length != 3)
                    {
                        Console.WriteLine("Format incorrect dans la ligne ignorée : " + line);
                        continue;
                    }

                    if (!double.TryParse(coefficients[0], out double a) ||
                        !double.TryParse(coefficients[1], out double b) ||
                        !double.TryParse(coefficients[2], out double c))
                    {
                        Console.WriteLine("Valeurs non valides dans la ligne ignorée : " + line);
                        continue;
                    }

                    // Vérifier si c'est une équation du second degré
                    if (a == 0)
                    {
                        writer.WriteLine($"{a:F2};{b:F2};{c:F2};invalide;invalide");
                        continue;
                    }

                    // Calcul du discriminant
                    double delta = b * b - 4 * a * c;
                    Complex solution1, solution2;

                    if (delta >= 0)
                    {
                        // Racines réelles
                        double sqrtDelta = Math.Sqrt(delta);
                        solution1 = new Complex(Math.Round((-b + sqrtDelta) / (2 * a), 2), 0);
                        solution2 = new Complex(Math.Round((-b - sqrtDelta) / (2 * a), 2), 0);
                    }
                    else
                    {
                        // Racines complexes
                        double sqrtAbsDelta = Math.Sqrt(-delta);
                        solution1 = new Complex(Math.Round(-b / (2 * a), 2), Math.Round(sqrtAbsDelta / (2 * a), 2));
                        solution2 = new Complex(Math.Round(-b / (2 * a), 2), Math.Round(-sqrtAbsDelta / (2 * a), 2));
                    }

                    // Écrire les résultats formatés dans result.csv
                    writer.WriteLine($"{a:F2};{b:F2};{c:F2};{FormatComplex(solution1)};{FormatComplex(solution2)}");
                }
            }

            Console.WriteLine("LA GENERATION DE result.csv A REUSSI");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur : {ex.Message}");
        }
    }

    // Fonction de formatage des nombres complexes avec deux décimales
    static string FormatComplex(Complex c)
    {
        string realPart = c.Real != 0 ? c.Real.ToString("F2") : "";
        string imaginaryPart = "";

        if (c.Imaginary != 0)
        {
            if (c.Imaginary == 1)
                imaginaryPart = "i";
            else if (c.Imaginary == -1)
                imaginaryPart = "-i";
            else
                imaginaryPart = $"{c.Imaginary.ToString("F2")}i";
        }

        // Combiner les parties réelles et imaginaires selon les cas
        if (realPart != "" && imaginaryPart != "")
            return $"{realPart}{(c.Imaginary > 0 ? "+" : "")}{imaginaryPart}";
        else if (realPart != "")
            return realPart;
        else
            return imaginaryPart;
    }
}
