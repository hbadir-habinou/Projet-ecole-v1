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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Code éventuel pour l'initialisation de Form1
            this.BackgroundImage = Properties.Resources.datachef_gradation; // Pour Form.cs
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Crée une instance de GenerationForm et l'affiche
            GenerationForm generationForm = new GenerationForm();
            generationForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Crée une instance de ResolutionForm et l'affiche
            ResolutionForm resolutionForm = new ResolutionForm();
            resolutionForm.Show();
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Code éventuel pour l'initialisation de Form1
        }
    }
}
