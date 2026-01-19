using System;
using System.IO;
using System.Windows.Forms;
using OfficeOpenXml;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms.DataVisualization.Charting;

namespace GestionEtudiant
{
    public partial class FinancialList : Form
    {
        private SortOrder sortOrder = SortOrder.Ascending;

        public FinancialList()
        {
            InitializeComponent();
            // Initialiser le chart1 comme invisible au démarrage
            chart1.Visible = false;

            // Initialisation des éléments ComboBox pour les colonnes à filtrer
            comboBox1.Items.AddRange(new string[]
            {
                "BILL NUMBER", "Student ID", "Nom", "Prenom",
                "Amount Pay", "Rest", "Date Versement"
            });

            ChargerDonneesDansListView();
        }

        private void ChargerDonneesDansListView()
        {
            listView1.Items.Clear();
            listView1.Columns.Clear();

            listView1.View = View.Details;
            listView1.FullRowSelect = true;

            // Ajout des colonnes au ListView
            listView1.Columns.Add("BILL NUMBER", 100);
            listView1.Columns.Add("Student ID", 100);
            listView1.Columns.Add("Nom", 150);
            listView1.Columns.Add("Prenom", 150);
            listView1.Columns.Add("Amount Pay", 100);
            listView1.Columns.Add("Rest", 100);
            listView1.Columns.Add("Date Versement", 150);

            string filePath = "finance.xlsx"; // Chemin du fichier Excel
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            if (File.Exists(filePath))
            {
                using (var package = new ExcelPackage(new FileInfo(filePath)))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets["Feuil1"];
                    int rowCount = worksheet.Dimension.Rows;

                    for (int row = 2; row <= rowCount; row++) // Ignorer la ligne d'en-tête
                    {
                        ListViewItem item = new ListViewItem(worksheet.Cells[row, 1].Text); // BILL NUMBER
                        item.SubItems.Add(worksheet.Cells[row, 2].Text); // Student ID
                        item.SubItems.Add(worksheet.Cells[row, 3].Text); // Nom
                        item.SubItems.Add(worksheet.Cells[row, 4].Text); // Prenom
                        item.SubItems.Add(worksheet.Cells[row, 5].Text); // Amount Pay
                        item.SubItems.Add(worksheet.Cells[row, 6].Text); // Rest
                        item.SubItems.Add(worksheet.Cells[row, 7].Text); // Date Versement

                        listView1.Items.Add(item);
                    }
                }
            }
            else
            {
                MessageBox.Show("Le fichier finance.xlsx n'a pas été trouvé.");
            }
        }

        private void FiltrerEtAfficherDonnees()
        {
            // Vérifie si un champ a été sélectionné dans la ComboBox
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un champ de recherche dans la liste déroulante.");
                return;
            }

            listView1.Items.Clear();

            string searchField = comboBox1.SelectedItem.ToString();
            string searchValue = textBox1.Text;
            int colIndex;

            // Associer le champ de recherche à l'index de la colonne
            switch (searchField)
            {
                case "BILL NUMBER":
                    colIndex = 0;
                    break;
                case "Student ID":
                    colIndex = 1;
                    break;
                case "Nom":
                    colIndex = 2;
                    break;
                case "Prenom":
                    colIndex = 3;
                    break;
                case "Amount Pay":
                    colIndex = 4;
                    break;
                case "Rest":
                    colIndex = 5;
                    break;
                case "Date Versement":
                    colIndex = 6;
                    break;
                default:
                    MessageBox.Show("Sélection invalide.");
                    return;
            }

            // Lire le fichier Excel et afficher les résultats de recherche
            string filePath = "finance.xlsx";
            if (File.Exists(filePath))
            {
                using (var package = new ExcelPackage(new FileInfo(filePath)))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets["Feuil1"];
                    int rowCount = worksheet.Dimension.Rows;

                    for (int row = 2; row <= rowCount; row++)
                    {
                        string cellValue = worksheet.Cells[row, colIndex + 1].Text;
                        if (cellValue.Equals(searchValue, StringComparison.OrdinalIgnoreCase))
                        {
                            ListViewItem item = new ListViewItem(worksheet.Cells[row, 1].Text); // BILL NUMBER
                            item.SubItems.Add(worksheet.Cells[row, 2].Text); // Student ID
                            item.SubItems.Add(worksheet.Cells[row, 3].Text); // Nom
                            item.SubItems.Add(worksheet.Cells[row, 4].Text); // Prenom
                            item.SubItems.Add(worksheet.Cells[row, 5].Text); // Amount Pay
                            item.SubItems.Add(worksheet.Cells[row, 6].Text); // Rest
                            item.SubItems.Add(worksheet.Cells[row, 7].Text); // Date Versement

                            listView1.Items.Add(item);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Le fichier finance.xlsx n'a pas été trouvé.");
            }
        }

     

        private void listView1_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (sortOrder == SortOrder.Ascending)
                sortOrder = SortOrder.Descending;
            else
                sortOrder = SortOrder.Ascending;

            listView1.ListViewItemSorter = new ListViewItemComparer(e.Column, sortOrder);
            listView1.Sort();
        }

        private class ListViewItemComparer : System.Collections.IComparer
        {
            private int col;
            private SortOrder order;
            public ListViewItemComparer(int column, SortOrder order)
            {
                col = column;
                this.order = order;
            }

            public int Compare(object x, object y)
            {
                int returnVal = String.Compare(
                    ((ListViewItem)x).SubItems[col].Text,
                    ((ListViewItem)y).SubItems[col].Text
                );

                if (order == SortOrder.Descending)
                    returnVal = -returnVal;

                return returnVal;
            }
        }
        private void ChargerEtAfficherDonneesGraphique()
        {
            string filePath = "finance.xlsx"; // Chemin du fichier Excel
            DateTime dateFixe = DateTime.Now; // Date fixe pour chaque transaction

            // Efface les données du graphique précédent
            chart1.Series.Clear();
            var series = new Series("Versements");
            series.ChartType = SeriesChartType.Column;

            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                int row = 2; // Commence après l'en-tête

                while (worksheet.Cells[row, 5].Value != null) // Colonne 5 pour le montant versé
                {
                    // Lecture du montant versé (colonne 5)
                    double montant;
                    if (double.TryParse(worksheet.Cells[row, 5].Text, out montant))
                    {
                        // Ajouter une bande pour chaque versement, avec la date fixe en abscisse et le montant en ordonnée
                        series.Points.AddXY(dateFixe.ToString("dd/MM/yyyy"), montant);
                    }

                    row++;
                }
            }

            // Ajout de la série au graphique et affichage
            chart1.Series.Add(series);
            chart1.Visible = true; // Rendre le graphique visible uniquement après actualisation
        }


        private void button1_Click_1(object sender, EventArgs e)
        {
            FiltrerEtAfficherDonnees();
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Afficher le chart1 lorsqu'on clique sur le bouton
            chart1.Visible = true;

            // Actualiser les données dans le chart
            ChargerEtAfficherDonneesGraphique();
        }
    }
}
