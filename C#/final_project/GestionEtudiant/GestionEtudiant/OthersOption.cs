using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace GestionEtudiant
{
    public partial class OthersOption : Form
    {
        public OthersOption()
        {
            InitializeComponent();
        }

        // Chargement initial
        private void OthersOption_Load(object sender, EventArgs e)
        {
            comboBox1.Items.AddRange(new[] { "B1", "B2", "B3" }); // Ajouter les niveaux au ComboBox
        }

        // Recherche dans le fichier CSV quand on clique sur le bouton "Search"
        private void button2_Click(object sender, EventArgs e)
        {
            RechercherEtAfficherEtudiant(textBox1.Text.ToUpper());
        }

        // Supprimer l'étudiant du fichier CSV quand on clique sur "Delete"
        private void button4_Click(object sender, EventArgs e)
        {
            // Récupère le matricule entré dans textBox1 et l'appelle en majuscule
            string matricule = textBox1.Text.ToUpper();

            // Appelle la méthode pour supprimer la ligne du fichier CSV
            SupprimerLigneEtudiant(matricule);
        }

        // Mettre à jour les informations de l'étudiant dans le fichier CSV
        private void button3_Click(object sender, EventArgs e)
        {

            // Récupère les valeurs du formulaire
            string matricule = textBox1.Text.ToUpper();
            string nouveauNom = textBox2.Text;
            string nouveauPrenom = textBox15.Text;
            DateTime nouvelleDateNaissance = dateTimePicker1.Value;
            string nouveauEmail = textBox4.Text;
            string nouveauNomParent = textBox5.Text;
            string nouveauEmailParent = textBox6.Text;
            string nouveauLevel = comboBox1.SelectedItem.ToString();

            // Appelle la méthode pour mettre à jour les informations dans le fichier CSV
            MettreAJourEtudiant(matricule, nouveauNom, nouveauPrenom, nouvelleDateNaissance, nouveauEmail, nouveauNomParent, nouveauEmailParent, nouveauLevel);
            ClearFields();
        }

        // Réinitialiser tous les champs
        private void button5_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // Fonction pour réinitialiser les champs du formulaire
        private void ClearFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox15.Clear();
            comboBox1.SelectedItem = null;
        }

        // Fermer le formulaire
        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }
        private void RechercherEtAfficherEtudiant(string matricule)
        {
            string filePath = "data.csv"; // Chemin du fichier CSV

            try
            {
                using (StreamReader sr = new StreamReader(filePath))
                {
                    string line;

                    // Parcours du fichier ligne par ligne
                    while ((line = sr.ReadLine()) != null)
                    {
                        string[] data = line.Split(';');

                        // Vérification si le matricule correspond
                        if (data[0].Trim().ToUpper() == matricule)
                        {
                            // Affichage des informations dans les TextBox et ComboBox
                            textBox2.Text = data[1];                  // Nom
                            textBox15.Text = data[2];                 // Prénom
                            dateTimePicker1.Value = DateTime.Parse(data[3]); // Date de naissance
                            textBox4.Text = data[4];                  // Email
                            textBox5.Text = data[5];                  // Nom du parent
                            textBox6.Text = data[6];                  // Email du parent
                            comboBox1.Text = data[7];                 // Niveau

                            return; // Arrêter la recherche une fois le matricule trouvé
                        }
                    }

                    // Message si le matricule n'est pas trouvé
                    MessageBox.Show("Matricule non trouvé.", "Recherche");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la lecture du fichier : " + ex.Message);
            }
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
        private void SupprimerLigneEtudiant(string matricule)
        {
            string filePath = "data.csv"; // Chemin du fichier CSV
            string tempFilePath = "temp_data.csv"; // Chemin pour le fichier temporaire

            try
            {
                bool matriculeTrouve = false;

                // Utilisation d'un fichier temporaire pour stocker les données sans la ligne à supprimer
                using (StreamReader sr = new StreamReader(filePath))
                using (StreamWriter sw = new StreamWriter(tempFilePath))
                {
                    string line;

                    // Lecture et écriture ligne par ligne
                    while ((line = sr.ReadLine()) != null)
                    {
                        string[] data = line.Split(';');

                        // Si le matricule ne correspond pas, on écrit la ligne dans le fichier temporaire
                        if (data[0].Trim().ToUpper() != matricule)
                        {
                            sw.WriteLine(line);
                        }
                        else
                        {
                            matriculeTrouve = true;
                        }
                    }
                }

                // Remplacement du fichier d'origine par le fichier temporaire si le matricule a été trouvé
                if (matriculeTrouve)
                {
                    File.Delete(filePath);
                    File.Move(tempFilePath, filePath);
                    MessageBox.Show("La ligne a été supprimée avec succès.", "Suppression");
                }
                else
                {
                    // Suppression du fichier temporaire et affichage d'un message si le matricule n'a pas été trouvé
                    File.Delete(tempFilePath);
                    MessageBox.Show("Matricule non trouvé.", "Suppression");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la suppression de la ligne : " + ex.Message);
            }
        }
        // Appel de la fonction dans le bouton
        private void MettreAJourEtudiant(string matricule, string nouveauNom, string nouveauPrenom, DateTime nouvelleDateNaissance, string nouveauEmail, string nouveauNomParent, string nouveauEmailParent, string nouveauLevel)
        {
            string filePath = "data.csv"; // Chemin du fichier CSV
            string tempFilePath = "temp_data.csv"; // Fichier temporaire pour stocker les données mises à jour

            try
            {
                bool matriculeTrouve = false;

                // Création du fichier temporaire avec les données mises à jour
                using (StreamReader sr = new StreamReader(filePath))
                using (StreamWriter sw = new StreamWriter(tempFilePath))
                {
                    string line;

                    // Lecture du fichier ligne par ligne
                    while ((line = sr.ReadLine()) != null)
                    {
                        string[] data = line.Split(';');

                        // Si le matricule correspond, on met à jour la ligne
                        if (data[0].Trim().ToUpper() == matricule)
                        {
                            // Mettre à jour les valeurs de la ligne
                            data[1] = nouveauNom;
                            data[2] = nouveauPrenom;
                            data[3] = nouvelleDateNaissance.ToString("yyyy-MM-dd"); // Format de la date
                            data[4] = nouveauEmail;
                            data[5] = nouveauNomParent;
                            data[6] = nouveauEmailParent;
                            data[7] = nouveauLevel;

                            // Réécrire la ligne mise à jour dans le fichier temporaire
                            sw.WriteLine(string.Join(";", data));
                            matriculeTrouve = true;
                        }
                        else
                        {
                            // Si ce n'est pas la ligne à mettre à jour, on l'écrit telle quelle
                            sw.WriteLine(line);
                        }
                    }
                }

                // Si le matricule a été trouvé, on remplace l'ancien fichier par le fichier temporaire
                if (matriculeTrouve)
                {
                    File.Delete(filePath); // Supprimer le fichier original
                    File.Move(tempFilePath, filePath); // Renommer le fichier temporaire pour remplacer l'original
                    MessageBox.Show("Les informations ont été mises à jour avec succès.", "Mise à jour");
                }
                else
                {
                    // Si le matricule n'a pas été trouvé, on supprime le fichier temporaire
                    File.Delete(tempFilePath);
                    MessageBox.Show("Matricule non trouvé.", "Mise à jour");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la mise à jour des informations : " + ex.Message);
            }
        }

        private void oTHERSOPTIONToolStripMenuItem_Click(object sender, EventArgs e)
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
            OthersOption otherOptionForm = new OthersOption();

            // Affiche le formulaire OtherOption
            otherOptionForm.Show();

            // Si tu veux fermer le formulaire actuel après avoir ouvert OtherOption,
            // tu peux décommenter la ligne suivante :
            this.Hide();
        }
    }
}
