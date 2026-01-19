using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GestionEtudiant
{
    public partial class AddStudent : Form
    {
        public AddStudent()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitializeForm();
        }

        // Initialise le formulaire avec la date actuelle et les derniers matricules
        private void InitializeForm()
        {
            textBox7.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            LoadLatestMatricules();
        }

        // Charge les derniers matricules de chaque classe depuis data.csv
        private void LoadLatestMatricules()
        {
            var matricules = new Dictionary<string, string> { { "B1", "" }, { "B2", "" }, { "B3", "" } };

            if (File.Exists("data.csv"))
            {
                var lines = File.ReadAllLines("data.csv");
                foreach (var line in lines)
                {
                    var columns = line.Split(';'); // Séparer avec des points-virgules
                    if (columns.Length > 0)
                    {
                        var matricule = columns[0];

                        // Vérifie que le matricule est au moins de longueur 4
                        if (matricule.Length >= 4)
                        {
                            var niveau = matricule.Substring(2, 2); // Extrait la classe (B1, B2 ou B3)

                            if (matricules.ContainsKey(niveau))
                            {
                                matricules[niveau] = matricule;
                            }
                        }
                    }
                }

                // Mise à jour des TextBox avec le prochain matricule généré
                textBox8.Text = GenerateNextMatricule(matricules["B1"], "B1");
                textBox9.Text = GenerateNextMatricule(matricules["B2"], "B2");
                textBox10.Text = GenerateNextMatricule(matricules["B3"], "B3");
            }
        }

        // Génère le prochain matricule pour la classe spécifiée
        private string GenerateNextMatricule(string lastMatricule, string niveau)
        {
            if (string.IsNullOrEmpty(lastMatricule))
            {
                // Si aucun matricule n'existe, on génère un matricule par défaut
                return DateTime.Now.ToString("yy") + niveau + "001"; // Exemple : "24B1001"
            }

            var classPrefix = lastMatricule.Substring(0, 3); // Par exemple, "24B"
            var num = int.Parse(lastMatricule.Substring(3)) + 1; // Incrémente le numéro
            return classPrefix + num.ToString("D4");
        }

        // Mise à jour de la date de naissance
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            textBox3.Text = dateTimePicker1.Value.ToString("dd/MM/yyyy");
        }

        // Vérifie que tous les champs requis sont remplis
        private bool CheckEmptyFields()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) || string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text) || string.IsNullOrWhiteSpace(textBox6.Text) ||
                string.IsNullOrWhiteSpace(textBox7.Text) || comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Tous les champs doivent être remplis.");
                return false;
            }
            return true;
        }

        // Gère le clic sur le bouton ADD
        private void button1_Click(object sender, EventArgs e)
        {
            if (!CheckEmptyFields()) return;
            AddStudentToCSV();
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            comboBox1.SelectedItem = null;
        }

        // Ajoute un étudiant dans le fichier CSV
        private void AddStudentToCSV()
        {
            string niveau = comboBox1.SelectedItem.ToString();
            string matricule = niveau == "B1" ? textBox8.Text :
                               niveau == "B2" ? textBox9.Text : textBox10.Text;
            int resteAPayer = GetRemainingFees(niveau);
            string line = $"{matricule};{textBox1.Text};{textBox2.Text};{textBox3.Text};{textBox4.Text};" +
                          $"{textBox5.Text};{textBox6.Text};{niveau};INSOLVABLE;{resteAPayer};{textBox7.Text}";

            try
            {
                // Vérifier si le fichier existe déjà
                bool fileExists = File.Exists("data.csv");

                // Ouvrir le fichier et ajouter les informations dans le fichier
                File.AppendAllText("data.csv", line + Environment.NewLine);

                // Si le fichier n'existait pas, ajouter les entêtes
                if (!fileExists)
                {
                    // Ajouter un en-tête
                    string header = "Matricule;Nom;Prénom;Date Naissance;Adresse;Email;Phone;Niveau;Statut;Reste à Payer;Date Inscription";
                    File.WriteAllText("data.csv", header + Environment.NewLine + line + Environment.NewLine);
                }

                MessageBox.Show("L'étudiant a été ajouté avec succès.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur s'est produite lors de l'ajout : {ex.Message}");
            }
        }

        // Renvoie le montant "reste à payer" en fonction de la classe
        private int GetRemainingFees(string niveau)
        {
            int resteAPayer = 0;
            switch (niveau)
            {
                case "B1":
                    resteAPayer = 1000000;
                    break;
                case "B2":
                    resteAPayer = 2000000;
                    break;
                case "B3":
                    resteAPayer = 3000000;
                    break;
                default:
                    resteAPayer = 0;
                    break;
            }
            return resteAPayer;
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

        private void lISTOFSTUDENTSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StudentList studentListForm = new StudentList();

            // Ouvrir le formulaire StudentList
            studentListForm.Show();

            // Fermer le formulaire actuel (optionnel)
            this.Hide();  // Si vous souhaitez fermer le formulaire actuel après redirection
        }

        private void mENUToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void mONEYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddMoney addMoneyForm = new AddMoney();

            // Ouvrir le formulaire StudentList
            addMoneyForm.Show();

            // Fermer le formulaire actuel (optionnel)
            this.Hide();  // Si vous souhaitez fermer le formulaire actuel après redirection
        }

        private void aDDSTUDENTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddStudent addStudentForm = new AddStudent();
            addStudentForm.Show();
            this.Hide();
        }

        private void lISTOFTRANSACTIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FinancialList financialListForm = new FinancialList();
            financialListForm.Show();
            this.Hide();
        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }
    }
    
}
