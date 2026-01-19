using OfficeOpenXml;
using System;
using System.IO;
using System.Windows.Forms;

namespace GraphicsStudent
{
    public partial class MoneyList : Form
    {
        public MoneyList()
        {
            InitializeComponent();
            comboBox1.Items.AddRange(new string[]
           {
                "Bill Number", "Student ID", "Nom", "Prenom",
                "Payment Amoun", "Stay", "Date"
           });
            ChargerDonneesDansListView();
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {
            // Code pour gérer le dessin si nécessaire
        }

        /// <summary>
        /// Charge les données du fichier Excel (finance.xlsx) dans le ListView.
        /// </summary>
        private void ChargerDonneesDansListView()
        {
            try
            {
                // Effacer tout le contenu du ListView avant de remplir avec de nouvelles données
                listView1.Items.Clear();

                // Définir les colonnes du ListView (nom des en-têtes)
                listView1.Columns.Clear();
                listView1.Columns.Add("Bill Number", 100);
                listView1.Columns.Add("Student ID", 100);
                listView1.Columns.Add("Nom", 150);
                listView1.Columns.Add("Prénom", 150);
                listView1.Columns.Add("Payment Amount", 150);
                listView1.Columns.Add("Stay", 100);
                listView1.Columns.Add("Date", 150);

                // Chemin du fichier Excel
                // Enregistrer les informations dans finance.xlsx (Feuil1)
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                string downloadsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", "students", "finance.xlsx");

                if (File.Exists(downloadsFolder))
                {
                    using (var package = new ExcelPackage(new FileInfo(downloadsFolder)))
                    {
                        // Accéder à la première feuille (Feuil1)
                        var worksheet = package.Workbook.Worksheets["Feuil1"];

                        // Récupérer les données de la feuille Excel (en supposant que les données commencent à la ligne 2)
                        int rowCount = worksheet.Dimension.End.Row;

                        for (int row = 2; row <= rowCount; row++)
                        {
                            // Lire les valeurs des cellules dans la ligne
                            string billNumber = worksheet.Cells[row, 1].Text;  // Colonne 1 : BILL NUMBER
                            string studentId = worksheet.Cells[row, 2].Text;   // Colonne 2 : STUDENT ID
                            string nom = worksheet.Cells[row, 3].Text;          // Colonne 3 : NOM
                            string prenom = worksheet.Cells[row, 4].Text;       // Colonne 4 : PRENOM
                            string paymentAmount = worksheet.Cells[row, 5].Text; // Colonne 5 : PAYMENT AMOUNT
                            string stay = worksheet.Cells[row, 6].Text;         // Colonne 6 : STAY
                            string date = worksheet.Cells[row, 7].Text;         // Colonne 7 : DATE

                            // Ajouter chaque ligne comme un item dans le ListView
                            ListViewItem item = new ListViewItem(billNumber);   // Bill Number
                            item.SubItems.Add(studentId);                        // Student ID
                            item.SubItems.Add(nom);                              // Nom
                            item.SubItems.Add(prenom);                           // Prénom
                            item.SubItems.Add(paymentAmount);                    // Payment Amount
                            item.SubItems.Add(stay);                             // Stay
                            item.SubItems.Add(date);                             // Date

                            // Ajouter l'item au ListView
                            listView1.Items.Add(item);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Le fichier finance.xlsx n'a pas été trouvé.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des données : " + ex.Message);
            }
        }

        /// <summary>
        /// Filtre et affiche les données dans le ListView en fonction des critères de recherche.
        /// </summary>
        private void FiltrerEtAfficherDonnees()
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un champ de recherche dans la liste déroulante.");
                return;
            }

            listView1.Items.Clear();

            string searchField = comboBox1.SelectedItem.ToString();
            string searchValue = textBox1.Text;
            int colIndex;

            // Associer le champ de recherche à l'index de la colonne Excel correspondante
            switch (searchField)
            {
                case "Bill Number":
                    colIndex = 1;
                    break;
                case "Student ID":
                    colIndex = 2;
                    break;
                case "Nom":
                    colIndex = 3;
                    break;
                case "Prénom":
                    colIndex = 4;
                    break;
                case "Payment Amount":
                    colIndex = 5;
                    break;
                case "Stay":
                    colIndex = 6;
                    break;
                case "Date":
                    colIndex = 7;
                    break;
                default:
                    MessageBox.Show("Sélection invalide.");
                    return;
            }

            // Charger les données depuis le fichier Excel et filtrer
            string downloadsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", "students", "finance.xlsx");

            if (File.Exists(downloadsFolder))
            {
                using (var package = new ExcelPackage(new FileInfo(downloadsFolder)))
                {
                    var worksheet = package.Workbook.Worksheets["Feuil1"];
                    int rowCount = worksheet.Dimension.End.Row;

                    for (int row = 2; row <= rowCount; row++)
                    {
                        // Vérifier si la valeur dans la colonne correspond à la recherche
                        if (worksheet.Cells[row, colIndex].Text.Equals(searchValue, StringComparison.OrdinalIgnoreCase))
                        {
                            ListViewItem item = new ListViewItem(worksheet.Cells[row, 1].Text);   // Bill Number
                            item.SubItems.Add(worksheet.Cells[row, 2].Text);                        // Student ID
                            item.SubItems.Add(worksheet.Cells[row, 3].Text);                        // Nom
                            item.SubItems.Add(worksheet.Cells[row, 4].Text);                        // Prénom
                            item.SubItems.Add(worksheet.Cells[row, 5].Text);                        // Payment Amount
                            item.SubItems.Add(worksheet.Cells[row, 6].Text);                        // Stay
                            item.SubItems.Add(worksheet.Cells[row, 7].Text);                        // Date

                            listView1.Items.Add(item); // Ajouter l'item au ListView
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Le fichier finance.xlsx n'a pas été trouvé.");
            }
        }
        private void rjButton1_Click(object sender, EventArgs e)
        {

            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rjButton7_Click(object sender, EventArgs e)
        {
            FiltrerEtAfficherDonnees();
        }

        private void MoneyList_Load(object sender, EventArgs e)
        {

        }

        private void rjButton4_Click(object sender, EventArgs e)
        {
            AddMoney addMoneyForm = new AddMoney();
            addMoneyForm.Show();
            this.Hide();
        }

        private void rjButton1_Click_1(object sender, EventArgs e)
        {

            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();

        }

        private void rjButton2_Click_1(object sender, EventArgs e)
        {



            MoneyList moneyList = new MoneyList();
            moneyList.Show();
            this.Hide();

        }

        private void rjButton3_Click_1(object sender, EventArgs e)
        {
            

            Chart chartForm = new Chart();
            chartForm.Show();
            this.Hide();
        }
    }
}
