using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EquationGraphique
{
    public partial class ResolutionForm : Form
    {
        public ResolutionForm()
        {
            InitializeComponent();
            textBox1.Visible = false;  // Masquer le textBox1 par défaut
            label3.Visible = false;     // Masquer label3 par défaut
        }

        private void label2_Click(object sender, EventArgs e)
        {
            // Méthode appelée lorsque label2 est cliqué (si nécessaire)
        }

        private void ButtonSelectFile_Click(object sender, EventArgs e)
        {
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Vérifier si un fichier est sélectionné et qu'il s'agit d'un fichier CSV
            if (string.IsNullOrEmpty(textBox1.Text) || !textBox1.Text.EndsWith(".csv"))
            {
                MessageBox.Show("Please select a valid CSV file..", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Appeler la fonction pour résoudre les équations
            bool success = Functions.ResoudreEquationsDepuisCSV(textBox1.Text);

            // Afficher un message de succès ou d'erreur
            MessageBox.Show(success ? "Results generated successfully in 'result.csv' in the downloads tab!" : "Error generating results.");
        }

        private void ResolutionForm_Load(object sender, EventArgs e)
        {
            // Méthode appelée lorsque le formulaire est chargé (si nécessaire)
        }

        // Déclarations vides pour d'autres événements, si nécessaire
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Méthode appelée lorsque le texte de textBox1 change
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            // Méthode appelée lorsque button1 est cliqué (si nécessaire)
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog
            {
                Title = "Select a CSV file",
                InitialDirectory = @"C:\",  // Chemin initial
                Filter = "Fichiers CSV (*.csv)|*.csv",  // Limite aux fichiers .csv
                FilterIndex = 1
            };

            // Ouvre la boîte de dialogue pour sélectionner le fichier
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Affiche le chemin du fichier sélectionné dans textBox1
                textBox1.Text = openFileDialog1.FileName;
                textBox1.Visible = true;   // Rendre le TextBox visible
                label3.Visible = true;     // Rendre le Label visible
            }
            else
            {
                textBox1.Text = "";  // Vider textBox1 si aucun fichier n'est sélectionné
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            // Vérifier si un fichier est sélectionné et qu'il s'agit d'un fichier CSV
            if (string.IsNullOrEmpty(textBox1.Text) || !textBox1.Text.EndsWith(".csv"))
            {
                MessageBox.Show("Please select a valid CSV file...", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Appeler la fonction pour résoudre les équations
            bool success = Functions.ResoudreEquationsDepuisCSV(textBox1.Text);

            // Afficher un message de succès ou d'erreur
            MessageBox.Show(success ? "Results generated successfully in 'result.csv' in the downloads tab!" : "Error generating results.");

        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.ShowDialog();
            this.Hide();
        }
    }
}
