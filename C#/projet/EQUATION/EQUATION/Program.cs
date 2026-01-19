using System;

class Program
{
    static void Main()
    {
        int choix;
        do
        {
            // Affichage du titre
            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine("------ RESOLUTION DES EQUATIONS DU 2ND DEGRE ---------");
            Console.WriteLine("------------ Sous la forme aX² + bX + c = 0 ----------");
            Console.WriteLine("------------------------------------------------------");

            // Demande des coefficients a, b, et c
            Console.Write("\nEntrez la valeur de a : ");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Entrez la valeur de b : ");
            double b = Convert.ToDouble(Console.ReadLine());

            Console.Write("Entrez la valeur de c : ");
            double c = Convert.ToDouble(Console.ReadLine());

            // Vérification si a est différent de 0 (sinon ce n'est pas une équation du second degré)
            if (a == 0)
            {
                Console.WriteLine("a ne peut pas être égal à 0. Ce n'est pas une équation du second degré.");
            }
            else
            {
                // Calcul du discriminant (delta)
                double delta = b * b - 4 * a * c;

                // Affichage du discriminant
                Console.WriteLine($"\nLe discriminant (delta) est : {delta}\n");

                // Cas où delta est positif
                if (delta > 0)
                {
                    double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                    Console.WriteLine($"Les solutions réelles sont : \nx1 = {x1} et x2 = {x2}");
                }
                // Cas où delta est égal à 0
                else if (delta == 0)
                {
                    double x = -b / (2 * a);
                    Console.WriteLine($"Il y a une solution réelle double : x = {x}");
                }
                // Cas où delta est négatif (solutions complexes)
                else
                {
                    double realPart = -b / (2 * a);
                    double imaginaryPart = Math.Sqrt(-delta) / (2 * a);
                    Console.WriteLine($"Les solutions complexes sont : \nx1 = {realPart} + {imaginaryPart}i et x2 = {realPart} - {imaginaryPart}i");
                }
            }

            // Demande à l'utilisateur s'il souhaite recommencer
            Console.Write("\nVoulez-vous recommencer ? (1 = Oui, 0 = Non) : ");
            choix = Convert.ToInt32(Console.ReadLine());

        } while (choix == 1);

        Console.WriteLine("Fin du programme.");
    }
} 