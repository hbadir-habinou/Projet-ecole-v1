using EquationTriangle;
using System;

class Program
{
    static void Main(string[] args)
    {
        // Changer la couleur de fond et du texte
        Console.BackgroundColor = ConsoleColor.Black;
        Console.ForegroundColor = ConsoleColor.Cyan;

        // Titre du programme
        Console.WriteLine("****************************************");
        Console.WriteLine("*           OUTIL MATHEMATIQUE         *");
        Console.WriteLine("*               DE B2A                  *");
        Console.WriteLine("****************************************");
        Console.WriteLine(); // Ligne vide pour aérer l'affichage

        // Boucle principale
        while (true)
        {
            // Menu des options
            Console.WriteLine("Choisissez une option :");
            Console.WriteLine("1 - Résoudre une équation du 2ème degré");
            Console.WriteLine("0 - Calculer l'aire d'un triangle");
            Console.Write("Votre choix : ");

            string choix = Console.ReadLine();

            // Vérification du choix
            if (choix == "1")
            {
                Console.WriteLine(); // Ligne vide pour aérer l'affichage
                // Appel à la fonction pour résoudre une équation du 2nd degré
                MathOperations.ResoudreEquationSecondDegre();
            }
            else if (choix == "0")
            {
                Console.WriteLine(); // Ligne vide pour aérer l'affichage
                // Appel à la fonction pour calculer l'aire d'un triangle
                MathOperations.CalculerAireTriangle();
            }
            else
            {
                Console.WriteLine("Choix invalide. Veuillez entrer 1 ou 0.");
            }

            // Message de fin
            Console.WriteLine(); // Ligne vide pour aérer l'affichage
            Console.Write("Voulez-vous revenir au menu principal ? (oui/non) : ");
            string reponse = Console.ReadLine().ToLower();
            if (reponse != "oui")
            {
                break; // Quitter la boucle et terminer le programme
            }
        }

        Console.WriteLine("Merci d'avoir utilisé l'outil ! Appuyez sur une touche pour quitter...");
        Console.ReadKey(); // Attendre que l'utilisateur appuie sur une touche
    }
}
