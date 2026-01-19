using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using OfficeOpenXml;  // Assurez-vous que EPPlus est installé pour manipuler Excel
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Microsoft.Office.Interop.Outlook;
using OutlookApp = Microsoft.Office.Interop.Outlook.Application;
using OutlookMail = Microsoft.Office.Interop.Outlook.MailItem;
using System.Diagnostics;
using System.Net.Mail;
using System.Net;
using Outlook = Microsoft.Office.Interop.Outlook; // Ajout d'un alias pour Outlook
namespace GestionEtudiant
{
    public partial class AddMoney : Form
    {
        public AddMoney()
        {
            InitializeComponent();
            InitialiserDateDansTextBox();
            ChargerDataDansComboBox();
            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged; // Lier l'événement ici

        }

        // Méthode pour initialiser la date et l'heure dans textBox3
        private void InitialiserDateDansTextBox()
        {
            textBox3.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        }

        // Méthode pour charger les données depuis data.csv dans comboBox1
        private void ChargerDataDansComboBox()
        {
            string filePath = "data.csv";
            List<StudentRecord> studentRecords = new List<StudentRecord>();

            if (File.Exists(filePath))
            {
                try
                {
                    using (StreamReader reader = new StreamReader(filePath))
                    {
                        string line;
                        bool isFirstLine = true;

                        // Lire chaque ligne du fichier
                        while ((line = reader.ReadLine()) != null)
                        {
                            // Sauter la première ligne si elle contient des en-têtes
                            if (isFirstLine)
                            {
                                isFirstLine = false;
                                continue;
                            }

                            // Séparer la ligne en colonnes
                            string[] data = line.Split(';');

                            // Vérifier qu'il y a bien au moins 3 colonnes
                            if (data.Length >= 3)
                            {
                                studentRecords.Add(new StudentRecord
                                {
                                    Matricule = data[0],
                                    Nom = data[1],
                                    Prenom = data[2]
                                });
                            }
                            else
                            {
                                MessageBox.Show("Format de ligne incorrect dans le fichier CSV.");
                            }
                        }
                    }

                    // Lier les données au comboBox1
                    comboBox1.DataSource = studentRecords;
                    comboBox1.DisplayMember = "DisplayText";  // Affiche Nom et Prénom
                    comboBox1.ValueMember = "Matricule"; // Associe le matricule à l'élément

                    // Configurer la largeur du ComboBox et de la liste déroulante
                    comboBox1.DropDownStyle = ComboBoxStyle.DropDownList; // Utiliser une liste déroulante
                                                                          // comboBox1.Width = 615; // Largeur du ComboBox
                                                                          // comboBox1.DropDownWidth = 139; // Largeur de la liste déroulante
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show("Erreur lors de la lecture du fichier CSV : " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Le fichier data.csv est introuvable.");
            }
        }

        // Méthode appelée lors du changement de sélection dans comboBox1
        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is StudentRecord selectedStudent)
            {
                // Affiche seulement le matricule dans textBox1
                textBox1.Text = selectedStudent.Matricule;
            }
        }

        // Modèle de données pour représenter chaque étudiant
        private class StudentRecord
        {
            public string Matricule { get; set; }
            public string Nom { get; set; }
            public string Prenom { get; set; }

            // Propriété pour afficher dans comboBox1
            public string DisplayText => $"{Matricule} {Nom} {Prenom}";
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void AddMoney_Load(object sender, EventArgs e)
        {

        }

        private void lISTOFSTUDENTSToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void mONEYToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void oTHERSOPTIONSToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void AddMoney_Load_1(object sender, EventArgs e)
        {

        }
        public void MettreAJourReste()
        {
            string filePath = @"data.csv"; // Chemin du fichier CSV
            string matriculeRecherche = textBox1.Text; // Matricule entré dans textBox1
            double montantVersement = Convert.ToDouble(textBox2.Text); // Montant entré dans textBox2

            // Lire les lignes du fichier CSV
            var lines = File.ReadAllLines(filePath).ToList();

            bool matriculeTrouve = false;

            for (int i = 1; i < lines.Count; i++) // Commence à 1 pour ignorer l'entête
            {
                var columns = lines[i].Split(';');

                if (columns[0] == matriculeRecherche) // Si matricule trouvé
                {
                    matriculeTrouve = true;
                    double reste = Convert.ToDouble(columns[9]); // Récupérer le reste à payer (10ᵉ colonne)

                    // Vérification de la condition sur le montant
                    bool montantValide = true;

                    // Test des conditions sur le matricule
                    if (matriculeRecherche.StartsWith("24B1") && montantVersement > 1000000)
                    {
                        montantValide = false;
                    }
                    else if (matriculeRecherche.StartsWith("24B2") && montantVersement > 2000000)
                    {
                        montantValide = false;
                    }
                    else if (matriculeRecherche.StartsWith("24B3") && montantVersement > 3000000)
                    {
                        montantValide = false;
                    }

                    // Si le montant est valide, on met à jour le reste
                    if (montantValide)
                    {
                        double nouveauReste = reste - montantVersement;

                        // Mise à jour du reste à payer dans la 10ᵉ colonne
                        columns[9] = nouveauReste.ToString();

                        // Si le reste est égal à 0, on marque le statut comme "solvable"
                        if (nouveauReste == 0)
                        {
                            columns[8] = "solvable"; // 9ᵉ colonne (index 8) devient "solvable"
                        }

                        // Mettre à jour la ligne dans le tableau
                        lines[i] = string.Join(";", columns);
                        break;
                    }
                    else
                    {
                        MessageBox.Show("Le montant à verser dépasse la limite autorisée pour ce matricule.");
                        return;
                    }
                }
            }

            // Si le matricule n'a pas été trouvé
            if (!matriculeTrouve)
            {
                MessageBox.Show("Matricule introuvable dans le fichier.");
                return;
            }

            // Réécrire le fichier CSV avec les modifications
            File.WriteAllLines(filePath, lines);
            MessageBox.Show("Le reste à payer a été mis à jour avec succès.");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MettreAJourReste();
            // Appeler la fonction pour enregistrer la transaction
            EnregistrerTransaction();
            //
            try
            {
                // Appel de la fonction pour remplir le reçu
                RemplirRecu();
                MessageBox.Show("Reçu rempli avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (System.Exception ex)
            {
                // Afficher un message d'erreur en cas de problème
                MessageBox.Show($"Une erreur s'est produite : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ExportFeuil2ToPdf();

            // Message de confirmation
            MessageBox.Show("Exportation de Feuil2 en PDF terminée et enregistrée dans le dossier 'recu' !");
            //email
              // Appelle la fonction SendEmailWithInvoice en passant textBox1
             SendEmailWithInvoice(textBox1);

        }


        public void EnregistrerTransaction()
        {
            string matricule = textBox1.Text;
            decimal montantPaye = Convert.ToDecimal(textBox2.Text);
            string commentaire = textBox3.Text;

            // Générer le numéro de versement unique sous la forme "241111vx"
            string numeroVersement = GenererNumeroVersement();

            // Chercher les informations du matricule dans data.csv
            string filePath = "data.csv";
            string[] lines = File.ReadAllLines(filePath);
            string[] studentInfo = lines
                .Skip(1)  // Ignore la première ligne (en-têtes)
                .Where(line => line.Split(';')[0] == matricule)  // Cherche le matricule dans la première colonne
                .FirstOrDefault()?.Split(';'); // Récupère la ligne et sépare par ';'

            if (studentInfo != null)
            {
                // Extraire les informations du matricule trouvé
                string nom = studentInfo[1];  // Nom dans la 2ème colonne
                string prenom = studentInfo[2];  // Prénom dans la 3ème colonne
                decimal resteAPayer = Convert.ToDecimal(studentInfo[9]);  // Reste à payer dans la 10ème colonne

                // Vérifier si le montant payé ne dépasse pas le reste à payer
                if (montantPaye <= resteAPayer)
                {
                    // Mettre à jour le reste à payer dans data.csv
                    resteAPayer -= montantPaye;
                    if (resteAPayer == 0)
                    {
                        // Si le reste est 0, marquer comme "solvable"
                        studentInfo[8] = "solvable";  // Remplace la valeur de la 9ème colonne par "solvable"
                    }

                    // Enregistrer les informations dans finance.xlsx (Feuil1)
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    string financeFilePath = "finance.xlsx";
                    using (var package = new ExcelPackage(new FileInfo(financeFilePath)))
                    {
                        var sheet = package.Workbook.Worksheets["Feuil1"];
                        int row = sheet.Dimension.End.Row + 1;  // Trouver la dernière ligne utilisée

                        // Insérer les données dans la nouvelle ligne de Feuil1
                        sheet.Cells[row, 1].Value = numeroVersement;  // Colonne 1: numéro de versement
                        sheet.Cells[row, 2].Value = matricule;  // Colonne 2: matricule
                        sheet.Cells[row, 3].Value = nom;  // Colonne 3: nom
                        sheet.Cells[row, 4].Value = prenom;  // Colonne 4: prénom
                        sheet.Cells[row, 5].Value = montantPaye;  // Colonne 5: montant payé
                        sheet.Cells[row, 6].Value = resteAPayer;  // Colonne 6: reste après paiement
                        sheet.Cells[row, 7].Value = commentaire;  // Colonne 7: commentaire

                        // Sauvegarder le fichier Excel
                        package.Save();
                    }

                    // Mettre à jour data.csv avec le reste à payer mis à jour
                    lines = lines.Select(line =>
                    {
                        if (line.Split(';')[0] == matricule)
                        {
                            // Remplacer la ligne du matricule avec les nouvelles informations
                            studentInfo[9] = resteAPayer.ToString();  // Mettre à jour la 10ème colonne
                            return string.Join(";", studentInfo);  // Reformer la ligne avec les nouvelles données
                        }
                        return line;  // Conserver les autres lignes inchangées
                    }).ToArray();

                    try
                    {
                        File.WriteAllLines(filePath, lines);
                    }
                    catch (IOException ex)
                    {
                        MessageBox.Show($"Erreur lors de la mise à jour de data.csv : {ex.Message}");
                        return;
                    }

                    // Remplir le reçu dans Feuil2 de finance.xlsx
                    RemplirRecu();

                    MessageBox.Show("Transaction enregistrée et fichiers mis à jour.");
                }
                else
                {
                    MessageBox.Show("Le montant payé ne peut pas dépasser le reste à payer.");
                }
            }
            else
            {
                MessageBox.Show("Matricule non trouvé dans data.csv.");
            }
        }

        private string GenererNumeroVersement()
        {
            // Générer un numéro de versement sous la forme "241111vx" où x est de 0001 à 9999
            Random random = new Random();
            int numero = random.Next(1, 10000);
            return "241112V" + numero.ToString("D4");  // Formater avec 4 chiffres
        }

        public void RemplirRecu()
        {
            string financeFilePath = "finance.xlsx";

            // Définir le contexte de licence
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            // Ouvrir le fichier Excel
            using (var package = new ExcelPackage(new FileInfo(financeFilePath)))
            {
                // Accéder à Feuil1 et Feuil2
                var sheet1 = package.Workbook.Worksheets["Feuil1"];
                var sheet2 = package.Workbook.Worksheets["Feuil2"];

                // Obtenir la dernière ligne remplie de Feuil1
                int lastRow = sheet1.Dimension.End.Row;

                // Extraire les informations de la dernière ligne
                string numeroVersement = sheet1.Cells[lastRow, 1].Text;    // Colonne 1 : numéro de versement
                string matricule = sheet1.Cells[lastRow, 2].Text;          // Colonne 2 : matricule
                string nom = sheet1.Cells[lastRow, 3].Text;                // Colonne 3 : nom
                string prenom = sheet1.Cells[lastRow, 4].Text;             // Colonne 4 : prénom
                decimal montantPaye = Convert.ToDecimal(sheet1.Cells[lastRow, 5].Text);  // Colonne 5 : montant payé
                decimal resteAPayer = Convert.ToDecimal(sheet1.Cells[lastRow, 6].Text);  // Colonne 6 : reste après paiement

                // Remplir les cellules dans Feuil2
                sheet2.Cells["D5"].Value = numeroVersement;   // Mettre le numéro de versement dans D5
                sheet2.Cells["D7"].Value = $"{nom} {prenom}"; // Mettre le nom et prénom combinés dans D7
                sheet2.Cells["D10"].Value = matricule;        // Mettre le matricule dans D10
                sheet2.Cells["D22"].Value = montantPaye;      // Mettre le montant payé dans D22
                sheet2.Cells["D24"].Value = resteAPayer;      // Mettre le reste à payer dans D24

                // Sauvegarder les modifications
                package.Save();
            }
        }

        private void aDDSTUDENTSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddStudent addStudentForm = new AddStudent();
            addStudentForm.Show();
            this.Hide();
        }

        private void lISTOFSTUDENTSToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            StudentList studentListForm = new StudentList();

            // Ouvrir le formulaire StudentList
            studentListForm.Show();

            // Fermer le formulaire actuel (optionnel)
            this.Hide();  // Si vous souhaitez fermer le formulaire actuel après redirection
        }

        private void mONEYToolStripMenuItem_Click_1(object sender, EventArgs e)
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

        private void oTHEROPTIONSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Crée une instance du formulaire OtherOption
            OthersOption otherOptionForm = new OthersOption();

            // Affiche le formulaire OtherOption
            otherOptionForm.Show();

            // Si tu veux fermer le formulaire actuel après avoir ouvert OtherOption,
            // tu peux décommenter la ligne suivante :
            this.Hide();
        }

        private void AddMoney_Load_2(object sender, EventArgs e)
        {

        }
        public void ExportFeuil2ToPdf()
        {
            // Chemin du script PowerShell (même répertoire que l'exécutable)
            string scriptPath = Path.Combine(Directory.GetCurrentDirectory(), "export_feuil2_to_pdf.ps1");

            // Configuration du processus PowerShell
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = "powershell.exe";
            psi.Arguments = $"-NoProfile -ExecutionPolicy Bypass -File \"{scriptPath}\"";
            psi.RedirectStandardOutput = true;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;

            // Exécuter le script PowerShell
            using (Process process = Process.Start(psi))
            {
                process.WaitForExit(); // Attendre la fin de l'exportation
            }
        }
        public static void SendEmailWithInvoice(System.Windows.Forms.TextBox textBox1) // Spécifie System.Windows.Forms.TextBox
        {
            try
            {
                // Chemin vers les fichiers CSV et dossier "recu"
                string csvFilePath = Path.Combine(Directory.GetCurrentDirectory(), "data.csv");
                string pdfDirectory = Path.Combine(Directory.GetCurrentDirectory(), "recu");

                // Récupération du matricule
                string matricule = textBox1.Text.Trim();
                if (string.IsNullOrEmpty(matricule))
                {
                    MessageBox.Show("Veuillez entrer un matricule.");
                    return;
                }

                // Recherche du matricule dans "data.csv" et extraction des emails
                string studentEmail = string.Empty;
                string parentEmail = string.Empty;

                using (var reader = new StreamReader(csvFilePath))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        var values = line.Split(';'); // Utilise le point-virgule comme séparateur
                        if (values[0].Trim() == matricule) // Vérifie le matricule en première colonne
                        {
                            studentEmail = values[4].Trim(); // Email de l'étudiant (5ème colonne)
                            parentEmail = values[6].Trim();  // Email du parent (7ème colonne)
                            break;
                        }
                    }
                }

                // Vérification si les emails ont bien été trouvés
                if (string.IsNullOrEmpty(studentEmail) || string.IsNullOrEmpty(parentEmail))
                {
                    MessageBox.Show("Matricule introuvable ou emails manquants.");
                    return;
                }

                // Récupérer le fichier PDF le plus récent dans le dossier "recu"
                string[] pdfFiles = Directory.GetFiles(pdfDirectory, "*.pdf");
                if (pdfFiles.Length == 0)
                {
                    MessageBox.Show("Aucun fichier PDF trouvé dans le dossier 'recu'.");
                    return;
                }

                string latestPdf = pdfFiles.OrderByDescending(f => File.GetCreationTime(f)).First();

                // Préparer le contenu de l'email
                string emailContent = "Bonjour,\n\nVeuillez trouver ci-joint le reçu de paiement. Merci pour votre confiance.\n\nCordialement,\nLa Pouleterie Institute";

                // Créer l'objet MailMessage
                var message = new MailMessage
                {
                    From = new MailAddress("gaza45palestine@gmail.com", "Free Palestine"),
                    Subject = "Reçu de paiement",
                    Body = emailContent,
                    IsBodyHtml = false
                };

                // Ajouter les destinataires
                message.To.Add(parentEmail);
                message.CC.Add(studentEmail);

                // Ajouter le fichier PDF en pièce jointe
                message.Attachments.Add(new System.Net.Mail.Attachment(latestPdf)); // Spécifie System.Net.Mail.Attachment

                // Configurer le client SMTP
                using (var smtp = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential("gaza45palestine@gmail.com", "vwkr pegm uzbo tuvg"),
                    EnableSsl = true,
                })
                {
                    // Envoyer l'email
                    smtp.Send(message);
                    MessageBox.Show($"Email envoyé avec succès à {parentEmail} (cc: {studentEmail})");
                }
            }
            catch (System.Exception ex) // Spécifie System.Exception
            {
                MessageBox.Show($"Erreur : {ex.Message}");
            }
        }

    }
}
