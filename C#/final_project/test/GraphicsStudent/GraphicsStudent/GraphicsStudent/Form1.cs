using System;
using System.Windows.Forms;
using GraphicsStudent.Data; // Importer l'espace de noms pour accéder à CreationVerification

namespace GraphicsStudent
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Créer le dossier et les fichiers nécessaires au démarrage
            CreationVerification.VerifyAndCreateFiles();

            // Ajouter les options dans la ComboBox
            comboBox1.Items.AddRange(new string[]
            {
                "Matricule", "Nom", "Prenom", "Date de Naissance",
                "Email", "Nom_Parent", "Email_Parent", "Niveau", "Solvabilite"
            });
            ChargerDonneesDansListView();
        }

        /// <summary>
        /// Événement déclenché lors du chargement du formulaire.
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            // Charger les données dans le ListView lors du démarrage

        }

        /// <summary>
        /// Charge les données du fichier CSV dans le ListView.
        /// </summary>
        private void ChargerDonneesDansListView()
        {
            try
            {
                // Effacer tout le contenu du ListView avant de remplir avec de nouvelles données
                listView1.Items.Clear();

                // Définir les colonnes du ListView (nom des en-têtes)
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

                // Chemin du fichier CSV
                string downloadsFolder = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + @"\Downloads\students\data.csv";

                if (System.IO.File.Exists(downloadsFolder))
                {
                    using (var sr = new System.IO.StreamReader(downloadsFolder))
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

            // Chemin du fichier CSV
            string downloadsFolder = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + @"\Downloads\students\data.csv";

            if (System.IO.File.Exists(downloadsFolder))
            {
                using (var sr = new System.IO.StreamReader(downloadsFolder))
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
                return; // Arrête l'exécution si la sélection est invalide
            }
            else
            {
                MessageBox.Show("Le fichier data.csv n'a pas été trouvé.");
            }
        }
        private void SupprimerEtudiant(string matricule)
        {
            try
            {
                // Récupérer le chemin du dossier "Téléchargements" de l'utilisateur
                string downloadsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");

                // Vérifier si le dossier 'students' existe dans le dossier Téléchargements
                string studentsFolder = Path.Combine(downloadsPath, "students");

                if (!Directory.Exists(studentsFolder))
                {
                    MessageBox.Show("Le dossier 'students' n'existe pas dans le dossier 'Téléchargements'.");
                    return;
                }

                // Définir le chemin complet du fichier CSV dans le dossier "students"
                string filePath = Path.Combine(studentsFolder, "data.csv");

                // Vérifier si le fichier 'data.csv' existe
                if (!File.Exists(filePath))
                {
                    MessageBox.Show("Le fichier 'data.csv' n'a pas été trouvé dans le dossier 'students'.");
                    return;
                }

                // Lire toutes les lignes du fichier CSV
                var lignes = File.ReadAllLines(filePath).ToList();

                // Supprimer la ligne qui correspond au matricule
                var ligneASupprimer = lignes.FirstOrDefault(ligne => ligne.Split(';')[0] == matricule);
                if (ligneASupprimer != null)
                {
                    lignes.Remove(ligneASupprimer);
                }
                else
                {
                    MessageBox.Show("Aucun étudiant avec ce matricule n'a été trouvé.");
                    return;
                }

                // Réécrire le fichier CSV sans la ligne supprimée
                File.WriteAllLines(filePath, lignes);
                MessageBox.Show("L'étudiant a été supprimé avec succès.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la suppression de l'étudiant : " + ex.Message);
            }
        }




        private void rjButton7_Click(object sender, EventArgs e)
        {
            FiltrerEtAfficherDonnees();

        }

        private void rjButton6_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un étudiant à supprimer.");
                return;
            }

            // Récupérer le matricule de la première colonne (colonne 0)
            string matriculeASupprimer = listView1.SelectedItems[0].SubItems[0].Text;

            // Demander confirmation à l'utilisateur
            DialogResult result = MessageBox.Show(
                $"Êtes-vous sûr de vouloir supprimer l'étudiant avec le matricule {matriculeASupprimer} ?",
                "Confirmer la suppression",
                MessageBoxButtons.YesNo
            );

            if (result == DialogResult.Yes)
            {
                // Appeler la méthode pour supprimer l'étudiant du fichier CSV
                SupprimerEtudiant(matriculeASupprimer);

                // Rafraîchir le ListView après suppression
                ChargerDonneesDansListView();
            }
        }

        private void rjButton5_Click(object sender, EventArgs e)
        {
            AddStudents addStudentForm = new AddStudents();
            addStudentForm.Show();

            this.Hide();
        }

        private void rjButton4_Click(object sender, EventArgs e)
        {

            // Vérifie si une ligne est sélectionnée
            if (listView1.SelectedItems.Count > 0)
            {
                // Récupère le matricule à partir de la première colonne de la ligne sélectionnée
                string matricule = listView1.SelectedItems[0].SubItems[0].Text;

                // Crée une nouvelle instance de UpdateStudent en passant le matricule
                UpdateStudent updateForm = new UpdateStudent(matricule);

                // Affiche le formulaire UpdateStudent
                updateForm.Show();
                this.Hide();
            }
            else
            {
                // Si aucune ligne n'est sélectionnée, afficher un message
                MessageBox.Show("Veuillez sélectionner un étudiant pour le mettre à jour.");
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
    }
}