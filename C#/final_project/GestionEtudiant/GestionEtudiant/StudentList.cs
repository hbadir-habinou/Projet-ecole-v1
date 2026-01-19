using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace GestionEtudiant
{
    public partial class StudentList : Form
    {
        public StudentList()
        {
            InitializeComponent();
            chart1.Visible = false; // Rendre le graphique invisible au démarrage
            // Ajouter des éléments dans la ComboBox lors de l'initialisation
            comboBox1.Items.AddRange(new string[] { "Matricule", "Nom", "Prenom", "Date de Naissance", "Email", "Nom_Parent", "Email_Parent", "Niveau", "Solvabilite" });
        }

        // Méthode pour charger les données dans le ListView depuis le fichier CSV
        private void ChargerDonneesDansListView()
        {
            try
            {
                // Effacer tout le contenu du ListView avant de remplir avec de nouvelles données
                listView1.Items.Clear();

                // Définir les colonnes du ListView (nom des entêtes)
                listView1.Columns.Clear();
                listView1.Columns.Add("ID", 100);
                listView1.Columns.Add("Nom", 150);
                listView1.Columns.Add("Prénom", 150);
                listView1.Columns.Add("Date de Naissance", 150);
                listView1.Columns.Add("Email", 200);
                listView1.Columns.Add("Nom Parent", 150);
                listView1.Columns.Add("Email Parent", 200);
                listView1.Columns.Add("Niveau", 100);
                listView1.Columns.Add("Statut", 100);
                listView1.Columns.Add("Reste", 100);
                listView1.Columns.Add("Date Inscription", 150);

                // Lire le fichier CSV
                string filePath = "data.csv"; // Chemin du fichier CSV

                if (File.Exists(filePath))
                {
                    using (StreamReader sr = new StreamReader(filePath))
                    {
                        string line;
                        bool isHeader = true;
                        while ((line = sr.ReadLine()) != null)
                        {
                            // Ignorer la première ligne si elle contient les en-têtes
                            if (isHeader)
                            {
                                isHeader = false;
                                continue;
                            }

                            // Diviser chaque ligne par le point-virgule
                            string[] data = line.Split(';');

                            // Ajouter chaque ligne comme un item dans le ListView
                            ListViewItem item = new ListViewItem(data[0]); // ID
                            item.SubItems.Add(data[1]); // Nom
                            item.SubItems.Add(data[2]); // Prénom
                            item.SubItems.Add(data[3]); // Date de Naissance
                            item.SubItems.Add(data[4]); // Email
                            item.SubItems.Add(data[5]); // Nom Parent
                            item.SubItems.Add(data[6]); // Email Parent
                            item.SubItems.Add(data[7]); // Niveau
                            item.SubItems.Add(data[8]); // Statut
                            item.SubItems.Add(data[9]); // Reste
                            item.SubItems.Add(data[10]); // Date Inscription

                            // Ajouter l'item au ListView
                            listView1.Items.Add(item);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Le fichier data.csv n'a pas été trouvé.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des données : " + ex.Message);
            }
        }

        // Méthode pour charger et filtrer les données en fonction de la sélection dans la ComboBox et de l'entrée dans TextBox
        // Méthode pour charger et rechercher les données dans le fichier CSV en fonction des critères
        // Méthode pour charger et rechercher les données dans le fichier CSV en fonction des critères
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

            // Associer le champ de recherche à l'index de la colonne CSV correspondante
            switch (searchField)
            {
                case "Matricule":
                    colIndex = 0;
                    break;
                case "Nom":
                    colIndex = 1;
                    break;
                case "Prenom":
                    colIndex = 2;
                    break;
                case "Date de Naissance":
                    colIndex = 3;
                    break;
                case "Email":
                    colIndex = 4;
                    break;
                case "Nom_Parent":
                    colIndex = 5;
                    break;
                case "Email_Parent":
                    colIndex = 6;
                    break;
                case "Niveau":
                    colIndex = 7;
                    break;
                case "Solvabilite":
                    colIndex = 8;
                    break;
                default:
                    MessageBox.Show("Sélection invalide.");
                    return;
            }

            // Lire le fichier CSV et afficher les résultats de recherche
            string filePath = "data.csv";
            if (File.Exists(filePath))
            {
                using (StreamReader sr = new StreamReader(filePath))
                {
                    string line;
                    bool isHeader = true;
                    while ((line = sr.ReadLine()) != null)
                    {
                        // Ignorer la ligne d'en-tête
                        if (isHeader)
                        {
                            isHeader = false;
                            continue;
                        }

                        // Diviser la ligne par le point-virgule
                        string[] data = line.Split(';');

                        // Vérifier si la valeur dans la colonne sélectionnée correspond à la recherche
                        if (data[colIndex].Equals(searchValue, StringComparison.OrdinalIgnoreCase))
                        {
                            ListViewItem item = new ListViewItem(data[0]); // Matricule
                            item.SubItems.Add(data[1]); // Nom
                            item.SubItems.Add(data[2]); // Prénom
                            item.SubItems.Add(data[3]); // Date de Naissance
                            item.SubItems.Add(data[4]); // Email
                            item.SubItems.Add(data[5]); // Nom Parent
                            item.SubItems.Add(data[6]); // Email Parent
                            item.SubItems.Add(data[7]); // Niveau
                            item.SubItems.Add(data[8]); // Solvabilité

                            listView1.Items.Add(item); // Ajouter l'item au ListView
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Le fichier data.csv n'a pas été trouvé.");
            }
        }



        // Méthode appelée lors du clic sur le bouton "Search"
        private void button1_Click(object sender, EventArgs e)
        {
            FiltrerEtAfficherDonnees(); // Appliquer le filtre et afficher les résultats
        }

        // Méthode appelée lors du chargement du formulaire
        private void StudentList_Load(object sender, EventArgs e)
        {
            ChargerDonneesDansListView(); // Charger les données complètes lors du chargement initial
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            FiltrerEtAfficherDonnees();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void mENUToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void aDDSTUDENTSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddStudentmODEL addStudentForm = new AddStudentmODEL();
            addStudentForm.Show();
            this.Hide();
        }

        private void lISTOFSTUDENTSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StudentList studentListForm = new StudentList();

            // Ouvrir le formulaire StudentList
            studentListForm.Show();

            // Fermer le formulaire actuel (optionnel)
            this.Hide();  // Si vous souhaitez fermer le formulaire actuel après redirection
        }

        private void mONEYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddMoney addMoneyForm = new AddMoney();

            // Ouvrir le formulaire StudentList
            addMoneyForm.Show();

            // Fermer le formulaire actuel (optionnel)
            this.Hide();  // Si vous souhaitez fermer le formulaire actuel après redirection
        }

        private void tRANSACTIONSLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FinancialList financialListForm = new FinancialList();
            financialListForm.Show();
            this.Hide();
        }

        private void oTHERSOPTIONSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Crée une instance du formulaire OtherOption
            OthersOption otherOptionForm = new OthersOption();

            // Affiche le formulaire OtherOption
            otherOptionForm.Show();

            // Si tu veux fermer le formulaire actuel après avoir ouvert OtherOption,
            // tu peux décommenter la ligne suivante :
            this.Hide();
        }
        private void ChargerEtAfficherStatutGraphique()
        {
            string filePath = "data.csv"; // Chemin du fichier CSV
            int countSolvable = 0;
            int countInsolvable = 0;

            try
            {
                // Lire chaque ligne du fichier CSV et ignorer la première ligne (en-tête)
                var lines = File.ReadAllLines(filePath).Skip(1);

                foreach (var line in lines)
                {
                    var columns = line.Split(';');

                    // Vérifier si la ligne a au moins 9 colonnes pour éviter les erreurs d'index
                    if (columns.Length >= 9)
                    {
                        string statut = columns[8].Trim().ToLower(); // Colonne 9 (index 8), convertie en minuscules

                        if (statut == "solvable")
                            countSolvable++;
                        else if (statut == "insolvable")
                            countInsolvable++;
                    }
                }

                // Effacer les anciennes données et configurer le graphique
                chart1.Series.Clear();
                var series = new Series("Statut Étudiants")
                {
                    ChartType = SeriesChartType.Pie // Diagramme circulaire
                };

                // Ajouter les données au graphique
                series.Points.AddXY("Solvable", countSolvable);
                series.Points.AddXY("Insolvable", countInsolvable);

                // Ajouter la série au chart et le rendre visible
                chart1.Series.Add(series);
                chart1.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des données : " + ex.Message);
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            ChargerEtAfficherStatutGraphique();
        }
    }
}
