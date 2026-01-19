using System;
using System.IO;
using System.Diagnostics;

class Resolver
{
    static void Main(string[] args)
    {
        // Vérification du fichier passé en argument
        if (args.Length != 1)
        {
            Console.WriteLine("Veuillez fournir le nom du fichier CSV en argument.");
            return;
        }

        // Emplacement du fichier CSV
        string csvPath = @"E:\KEYCE\BACHELOR2\C#\projet\EquationExcel\csv_produit\" + args[0];
        if (!File.Exists(csvPath))
        {
            Console.WriteLine($"Le fichier {csvPath} n'existe pas.");
            return;
        }

        // Emplacement de equation.exe
        string equationExePath = @"E:\KEYCE\BACHELOR2\C#\projet\EquationExcel\equation\bin\Debug\net8.0\equation.exe";

        try
        {
            using (StreamReader reader = new StreamReader(csvPath))
            {
                // Lire l'en-tête et l'ignorer
                reader.ReadLine();

                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    // Récupérer les coefficients a, b et c
                    string[] coefficients = line.Split(';');
                    if (coefficients.Length != 3)
                    {
                        Console.WriteLine("Format de ligne incorrect, ignoré : " + line);
                        continue;
                    }

                    string a = coefficients[0];
                    string b = coefficients[1];
                    string c = coefficients[2];

                    // Appeler equation.exe avec a, b, c comme arguments
                    ProcessStartInfo psi = new ProcessStartInfo
                    {
                        FileName = equationExePath,
                        Arguments = $"{a} {b} {c}",
                        RedirectStandardOutput = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };

                    using (Process process = Process.Start(psi))
                    {
                        string result = process.StandardOutput.ReadToEnd();
                        Console.WriteLine($"Résultat pour l'équation ({a}, {b}, {c}) : {result}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors de la lecture ou du traitement du fichier : {ex.Message}");
        }
    }
}
