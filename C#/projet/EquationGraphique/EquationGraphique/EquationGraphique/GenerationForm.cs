using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace EquationGraphique
{
    public partial class GenerationForm : Form
    {
        public GenerationForm()
        {
            InitializeComponent();
          
            // Masquer les champs min et max par défaut
            textBox1.Visible = false;
            textBox2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
        }

        private void GenerationForm_Load(object sender, EventArgs e)
        {
            // Méthode appelée lors du chargement de GenerationForm
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Récupère le nombre de lignes
            int numberOfLines = (int)numericUpDown1.Value;

            // Vérifie si le nombre de lignes est inférieur ou égal à 0
            if (numberOfLines <= 0)
            {
                MessageBox.Show("Error: The number of rows must be greater than 0.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Valeurs par défaut pour min et max
            int min = -100, max = 100;

            if (checkBox1.Checked) // Si le mode avancé est activé
            {
                if (int.TryParse(textBox1.Text, out int parsedMin))
                    min = parsedMin;

                if (int.TryParse(textBox2.Text, out int parsedMax))
                    max = parsedMax;
            }

            // Appel de la méthode de génération dans Functions.cs
            bool isGenerated = Functions.GenerateCsvFile(numberOfLines, min, max);

            // Message de confirmation ou d'erreur
            MessageBox.Show(isGenerated ? "\r\nFile generated successfully in the download tab!" : "Failed to generate file.");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Méthode appelée lorsque le texte de textBox1 change
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            // Méthode appelée lorsque le texte de textBox2 change
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            // Méthode appelée lorsque la valeur de numericUpDown1 change
        }

        private void label2_Click(object sender, EventArgs e)
        {
            // Méthode appelée lorsque label2 est cliqué 
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            // Affiche les zones de texte min et max lorsque le mode avancé est coché
            bool isChecked = checkBox1.Checked;
            textBox1.Visible = isChecked;
            textBox2.Visible = isChecked;
            label3.Visible = isChecked;
            label4.Visible = isChecked;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.ShowDialog();
            this.Hide();
        }
    }
}