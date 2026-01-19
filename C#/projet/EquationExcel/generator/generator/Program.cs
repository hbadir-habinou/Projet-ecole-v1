using System;
using System.IO;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        // Vérification de l'argument
        if (args.Length != 1 || !int.TryParse(args[0], out int n) || n < 1 || n >= 1000)
        {
            Console.WriteLine("Veuillez fournir un nombre entier inférieur à 1000 comme argument.");
            return;
        }

        // Emplacement du fichier
        string filePath = @"E:\KEYCE\BACHELOR2\C#\projet\EquationExcel\csv_produit\liste.csv";

        // Génération du fichier CSV
        try
        {
            using (StreamWriter writer = new StreamWriter(filePath, false)) // false pour écraser le fichier
            {
                writer.WriteLine("a;b;c"); // En-tête des colonnes avec point-virgule comme séparateur
                Random rnd = new Random();

                for (int i = 0; i < n; i++)
                {
                    int a = rnd.Next(-100, 101);
                    int b = rnd.Next(-100, 101);
                    int c = rnd.Next(-100, 101);

                    writer.WriteLine($"{a};{b};{c}"); // Séparation des valeurs avec point-virgule
                }
            }

            Console.WriteLine("LA GENERATION A REUSSI");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors de la génération du fichier : {ex.Message}");
        }
    }
}
