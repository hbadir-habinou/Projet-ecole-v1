using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using OfficeOpenXml;
using System.Windows.Forms.DataVisualization.Charting;

namespace GraphicsStudent
{
    public partial class Chart : Form
    {
        public Chart()
        {
            InitializeComponent();

            // Appeler les fonctions pour initialiser les graphiques
            InitialiserGraphiqueSolvabilite();
            ChargerEtAfficherDonneesGraphique();
        }

        private void InitialiserGraphiqueSolvabilite()
        {
            try
            {
                string downloadsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
                string csvFilePath = Path.Combine(downloadsFolder, "students", "data.csv");

                if (!File.Exists(csvFilePath))
                {
                    MessageBox.Show("Le fichier data.csv est introuvable dans le dossier 'students'.");
                    return;
                }

                int solvable = 0;
                int insolvent = 0;

                using (var reader = new StreamReader(csvFilePath))
                {
                    bool isHeader = true;
                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        if (isHeader)
                        {
                            isHeader = false; // Ignorer l'en-tête
                            continue;
                        }

                        string[] columns = line.Split(';'); // Adapte le séparateur si besoin
                        if (columns.Length > 8) // Vérifie qu'on a assez de colonnes
                        {
                            string solvability = columns[8].Trim().ToLower(); // 9ème colonne
                            if (solvability == "solvable")
                            {
                                solvable++;
                            }
                            else if (solvability == "insolvable")
                            {
                                insolvent++;
                            }
                        }
                    }
                }

                // Configurer le graphique circulaire pour la solvabilité
                chart1.Series.Clear();
                Series series = chart1.Series.Add("Solvabilité");
                series.ChartType = SeriesChartType.Pie;
                series.Points.AddXY("Solvables", solvable);
                series.Points.AddXY("Insolvables", insolvent);

                chart1.Titles.Clear();
                chart1.Titles.Add("Répartition Solvabilité");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'initialisation du graphique de solvabilité : " + ex.Message);
            }
        }

        private void ChargerEtAfficherDonneesGraphique()
        {
            try
            {
                // Chemin vers le répertoire de téléchargement par défaut de l'utilisateur
                string downloadsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
                string excelFilePath = Path.Combine(downloadsFolder, "students", "finance.xlsx"); // Chemin du fichier finance.xlsx

                if (!File.Exists(excelFilePath))
                {
                    MessageBox.Show("Le fichier finance.xlsx est introuvable dans le dossier 'students'.");
                    return;
                }

                // Fixe une date pour chaque transaction (facilité pour cette démonstration)
                DateTime dateFixe = DateTime.Now;

                // Efface les données du graphique précédent
                chart2.Series.Clear();
                var series = new Series("Versements");
                series.ChartType = SeriesChartType.Column;

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using (var package = new ExcelPackage(new FileInfo(excelFilePath)))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0]; // On prend la première feuille
                    int row = 2; // Commence après l'en-tête

                    while (worksheet.Cells[row, 5].Value != null) // Vérifie si la cellule de la colonne 5 est non vide
                    {
                        // Lecture du montant versé dans la colonne 5
                        double montant;
                        if (double.TryParse(worksheet.Cells[row, 5].Text, out montant))
                        {
                            // Ajouter un bâton pour chaque transaction
                            string label = $"Paiement {row - 1}"; // Étiquette basée sur l'index
                            series.Points.AddXY(label, montant);
                        }

                        row++; // Passer à la ligne suivante
                    }
                }

                // Ajout de la série au graphique
                chart2.Series.Add(series);
                chart2.Titles.Clear();
                chart2.Titles.Add("Montants des versements individuels");
                chart2.Visible = true; // Afficher le graphique uniquement après le chargement
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des données pour le graphique : " + ex.Message);
            }
        }


        private void chart1_Click(object sender, EventArgs e)
        {
        }

        private void chart2_Click(object sender, EventArgs e)
        {
        }

        private void rjButton5_Click(object sender, EventArgs e)
        {
            InitialiserGraphiqueSolvabilite();
            ChargerEtAfficherDonneesGraphique();
        }




        private void rjButton2_Click(object sender, EventArgs e)
        {
            MoneyList moneyList = new MoneyList();
            moneyList.Show();
            this.Hide();
        }

        private void rjButton3_Click(object sender, EventArgs e)
        {
            Chart chartForm = new Chart();
            chartForm.Show();
            this.Hide();
        }

        private void rjButton1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}
