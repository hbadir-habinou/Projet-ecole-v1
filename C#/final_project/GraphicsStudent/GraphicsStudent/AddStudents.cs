using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace GraphicsStudent
{
    public partial class AddStudents : Form
    {
        public AddStudents()
        {
            InitializeComponent();
            textBox7.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            LoadLatestMatricules();
        }

        // Chemin vers le dossier "students" dans le répertoire des téléchargements
        private string GetStudentsDirectory()
        {
            string downloadsPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + @"\Downloads\students";
            return downloadsPath;
        }

        // Charge les derniers matricules de chaque classe depuis data.csv
        private void LoadLatestMatricules()
        {
            var matricules = new Dictionary<string, string> { { "B1", "" }, { "B2", "" }, { "B3", "" } };
            string dataFilePath = Path.Combine(GetStudentsDirectory(), "data.csv");

            if (File.Exists(dataFilePath))
            {
                var lines = File.ReadAllLines(dataFilePath);
                foreach (var line in lines.Skip(1)) // Skip header
                {
                    var columns = line.Split(';'); // Séparer avec des points-virgules
                    if (columns.Length > 0)
                    {
                        var matricule = columns[0];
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
                return DateTime.Now.ToString("yy") + niveau + "001"; // Exemple : "24B1001"
            }

            var classPrefix = lastMatricule.Substring(0, 3); // Par exemple, "24B"
            var num = int.Parse(lastMatricule.Substring(3)) + 1; // Incrémente le numéro
            return classPrefix + num.ToString("D4");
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
                string dataFilePath = Path.Combine(GetStudentsDirectory(), "data.csv");
                bool fileExists = File.Exists(dataFilePath);

                // Si le fichier n'existe pas, ajouter un en-tête
                if (!fileExists)
                {
                    string header = "Matricule;Nom;Prénom;Date Naissance;Adresse;Email;Phone;Niveau;Statut;Reste à Payer;Date Inscription";
                    File.WriteAllText(dataFilePath, header + Environment.NewLine);
                }

                // Ajouter la nouvelle ligne à la fin du fichier
                File.AppendAllText(dataFilePath, line + Environment.NewLine);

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



        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rjButton5_Click(object sender, EventArgs e)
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
            // Créer une nouvelle instance de Form1
            Form1 form1 = new Form1();

            // Afficher Form1
            form1.Show();

            // Masquer le formulaire actuel (UpdateStudent)
            this.Hide();

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            textBox3.Text = dateTimePicker1.Value.ToString("dd/MM/yyyy");
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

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

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
