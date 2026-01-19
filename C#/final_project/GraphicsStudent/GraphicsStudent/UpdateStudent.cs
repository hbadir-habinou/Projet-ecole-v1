using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace GraphicsStudent
{
    public partial class UpdateStudent : Form
    {
        private string matricule;

        // Constructeur pour initialiser le formulaire avec le matricule sélectionné
        public UpdateStudent(string matricule)
        {
            InitializeComponent();
            this.matricule = matricule;
        }

        private void UpdateStudent_Load(object sender, EventArgs e)
        {
            // Charger les données de l'étudiant lors de l'ouverture du formulaire
            LoadStudentData();
        }

        // Méthode pour charger les données de l'étudiant depuis le fichier CSV
        private void LoadStudentData()
        {
            try
            {
                // Trouver le chemin du fichier data.csv dans le dossier students
                string downloadsPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + @"\Downloads";
                string studentsDirectory = Path.Combine(downloadsPath, "students");
                string dataFilePath = Path.Combine(studentsDirectory, "data.csv");

                if (File.Exists(dataFilePath))
                {
                    var lines = File.ReadAllLines(dataFilePath);

                    // Recherche du matricule dans la première colonne du fichier CSV
                    foreach (var line in lines.Skip(1)) // On saute l'entête
                    {
                        var columns = line.Split(';');
                        if (columns[0] == matricule) // Si le matricule correspond
                        {
                            // Charger les informations dans les contrôles
                            textBox1.Text = columns[1]; // First name (2ème colonne)
                            textBox2.Text = columns[2]; // Last name (3ème colonne)
                            dateTimePicker1.Value = DateTime.Parse(columns[3]); // Date de naissance (4ème colonne)
                            textBox4.Text = columns[4]; // Adresse (5ème colonne)
                            textBox5.Text = columns[5]; // Email (6ème colonne)
                            textBox6.Text = columns[6]; // Téléphone (7ème colonne)
                            textBox7.Text = columns[0]; // Matricule (1ère colonne)
                            break; // Si trouvé, on arrête la recherche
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
                MessageBox.Show($"Une erreur est survenue lors du chargement des données : {ex.Message}");
            }
        }

        private void rjButton5_Click(object sender, EventArgs e)
        {
            // Récupère les nouvelles informations depuis les contrôles du formulaire
            string firstName = textBox1.Text;
            string lastName = textBox2.Text;
            string birthDate = dateTimePicker1.Value.ToString("dd/MM/yyyy");
            string address = textBox4.Text;
            string email = textBox5.Text;
            string phone = textBox6.Text;

            // Ouvre et lit le fichier data.csv
            string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", "students", "data.csv");

            // Lire toutes les lignes du fichier
            List<string> lines = new List<string>(File.ReadAllLines(filePath));

            // Cherche la ligne correspondant au matricule de l'étudiant
            for (int i = 0; i < lines.Count; i++)
            {
                string line = lines[i];
                string[] columns = line.Split(';');

                // Si le matricule correspond
                if (columns[0] == matricule)
                {
                    // Remplace les informations dans la ligne
                    columns[1] = firstName;   // 2ème colonne: First Name
                    columns[2] = lastName;    // 3ème colonne: Last Name
                    columns[3] = birthDate;   // 4ème colonne: Date Naissance
                    columns[4] = address;     // 5ème colonne: Address
                    columns[5] = email;       // 6ème colonne: Email
                    columns[6] = phone;       // 7ème colonne: Phone

                    // Reconstruire la ligne avec les nouvelles données
                    lines[i] = string.Join(";", columns);
                    break;  // Sortir de la boucle une fois la ligne trouvée
                }
            }

            // Écrire les lignes mises à jour dans le fichier
            File.WriteAllLines(filePath, lines);

            // Afficher un message de confirmation
            MessageBox.Show("Les informations de l'étudiant ont été mises à jour.");
            // Créer une nouvelle instance de Form1
            Form1 form1 = new Form1();

            // Afficher Form1
            form1.Show();

            // Masquer le formulaire actuel (UpdateStudent)
            this.Hide();
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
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
    }
}
