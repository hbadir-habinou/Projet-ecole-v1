using System;
using System.IO;
using System.Windows.Forms;
using OfficeOpenXml;

namespace GraphicsStudent.Data
{
    internal class CreationVerification
    {
        public static void VerifyAndCreateFiles()
        {
            // Obtenir le chemin du dossier Téléchargements par défaut
            string downloadsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");

            // Créer un sous-dossier "students" dans Téléchargements
            string studentsFolder = Path.Combine(downloadsFolder, "students");
            if (!Directory.Exists(studentsFolder))
            {
                Directory.CreateDirectory(studentsFolder);
                MessageBox.Show($"Dossier créé : {studentsFolder}");
            }

            // Définir les chemins des fichiers dans le dossier students
            string csvFilePath = Path.Combine(studentsFolder, "data.csv");
            string targetExcelFilePath = Path.Combine(studentsFolder, "finance.xlsx");

            // Chemin du fichier source Excel (dans le répertoire du programme)
            string sourceExcelFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "finance.xlsx");

            try
            {
                // Vérifier et créer le fichier data.csv
                if (!File.Exists(csvFilePath))
                {
                    using (StreamWriter writer = new StreamWriter(csvFilePath))
                    {
                        // Écrire les en-têtes et les données
                        writer.WriteLine("ID;Nom;Prenom;DateDeNaissance;Email;NomParent;EmailParent;Niveau;Statut;Reste;DateInscription");
                        writer.WriteLine("24B1001;Palestine;Gaza;02/05/2007;ramanabdou507@gmail.com;Abdel;issaraman25@gmail.com;B1;INSOLVABLE;1000000;11/11/2024 16:30");
                        writer.WriteLine("24B1002;South;Korea;02/10/2007;issaraman68@gmail.com;Suk Yeon;issaraman25@gmail.com;B1;INSOLVABLE;1000000;11/11/2024 17:26");
                    }
                    MessageBox.Show($"Fichier créé : {csvFilePath}");
                }
                else
                {
                    MessageBox.Show("Le fichier data.csv existe déjà.");
                }

                // Vérifier et copier le fichier finance.xlsx
                if (File.Exists(sourceExcelFilePath))
                {
                    if (!File.Exists(targetExcelFilePath))
                    {
                        File.Copy(sourceExcelFilePath, targetExcelFilePath);
                        MessageBox.Show($"Fichier Excel copié de {sourceExcelFilePath} vers {targetExcelFilePath}");
                    }
                    else
                    {
                        MessageBox.Show("Le fichier finance.xlsx existe déjà dans le dossier cible.");
                    }
                }
                else
                {
                    MessageBox.Show($"Fichier source finance.xlsx introuvable dans {sourceExcelFilePath}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la création ou la copie des fichiers : {ex.Message}");
            }
        }
    }
}
