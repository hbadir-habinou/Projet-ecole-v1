using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Windows.Forms;
using OfficeOpenXml;

namespace GraphicsStudent
{
    public partial class AddMoney : Form
    {
        public AddMoney()
        {
            InitializeComponent();
            textBox3.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            ChargerDataDansComboBox();  // Charger les données au démarrage
                                        // S'assurer que l'événement est abonné
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;

        }

        // Méthode pour charger les données depuis data.csv dans comboBox1
        private void ChargerDataDansComboBox()
        {
            string userDownloadsPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + @"\Downloads\students";
            string filePath = Path.Combine(userDownloadsPath, "data.csv");
            List<StudentRecord> studentRecords = new List<StudentRecord>();

            if (File.Exists(filePath))
            {
                try
                {
                    using (StreamReader reader = new StreamReader(filePath))
                    {
                        string line;
                        bool isFirstLine = true;

                        while ((line = reader.ReadLine()) != null)
                        {
                            if (isFirstLine)
                            {
                                isFirstLine = false;
                                continue;
                            }

                            string[] data = line.Split(';');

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

                    comboBox1.DataSource = studentRecords;
                    comboBox1.DisplayMember = "DisplayText";
                    comboBox1.ValueMember = "Matricule";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de la lecture du fichier CSV : " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Le fichier data.csv est introuvable.");
            }
        }

        // Méthode de mise à jour du reste à payer après un versement
        public void MettreAJourReste()
        {
            string userDownloadsPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + @"\Downloads\students";
            string filePath = Path.Combine(userDownloadsPath, "data.csv");
            string matriculeRecherche = textBox1.Text;
            double montantVersement = Convert.ToDouble(textBox2.Text);

            var lines = File.ReadAllLines(filePath).ToList();
            bool matriculeTrouve = false;

            for (int i = 1; i < lines.Count; i++)
            {
                var columns = lines[i].Split(';');

                if (columns[0] == matriculeRecherche)
                {
                    matriculeTrouve = true;
                    double reste = Convert.ToDouble(columns[9]);

                    bool montantValide = true;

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

                    if (montantValide)
                    {
                        double nouveauReste = reste - montantVersement;

                        columns[9] = nouveauReste.ToString();

                        if (nouveauReste == 0)
                        {
                            columns[8] = "solvable";
                        }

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

            if (!matriculeTrouve)
            {
                MessageBox.Show("Matricule introuvable dans le fichier.");
                return;
            }

            File.WriteAllLines(filePath, lines);
            MessageBox.Show("Le reste à payer a été mis à jour avec succès.");
        }

        // Enregistrer la transaction dans finance.xlsx
        public void EnregistrerTransaction()
        {
            string matricule = textBox1.Text;
            decimal montantPaye = Convert.ToDecimal(textBox2.Text);
            string commentaire = textBox3.Text;
            string numeroVersement = GenererNumeroVersement();

            string userDownloadsPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + @"\Downloads\students";
            string dataFilePath = Path.Combine(userDownloadsPath, "data.csv");
            string[] lines = File.ReadAllLines(dataFilePath);

            string[] studentInfo = lines
                .Skip(1)
                .Where(line => line.Split(';')[0] == matricule)
                .FirstOrDefault()?.Split(';');

            if (studentInfo != null)
            {
                string nom = studentInfo[1];
                string prenom = studentInfo[2];
                decimal resteAPayer = Convert.ToDecimal(studentInfo[9]);

                if (montantPaye <= resteAPayer)
                {
                    resteAPayer -= montantPaye;
                    if (resteAPayer == 0)
                    {
                        studentInfo[8] = "solvable";
                    }
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    string financeFilePath = Path.Combine(userDownloadsPath, "finance.xlsx");
                    using (var package = new ExcelPackage(new FileInfo(financeFilePath)))
                    {
                        var sheet = package.Workbook.Worksheets["Feuil1"];
                        int row = sheet.Dimension.End.Row + 1;

                        sheet.Cells[row, 1].Value = numeroVersement;
                        sheet.Cells[row, 2].Value = matricule;
                        sheet.Cells[row, 3].Value = nom;
                        sheet.Cells[row, 4].Value = prenom;
                        sheet.Cells[row, 5].Value = montantPaye;
                        sheet.Cells[row, 6].Value = resteAPayer;
                        sheet.Cells[row, 7].Value = commentaire;

                        package.Save();
                    }

                    lines = lines.Select(line =>
                    {
                        if (line.Split(';')[0] == matricule)
                        {
                            studentInfo[9] = resteAPayer.ToString();
                            return string.Join(";", studentInfo);
                        }
                        return line;
                    }).ToArray();

                    try
                    {
                        File.WriteAllLines(dataFilePath, lines);
                    }
                    catch (IOException ex)
                    {
                        MessageBox.Show($"Erreur lors de la mise à jour de data.csv : {ex.Message}");
                        return;
                    }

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

        // Générer un numéro de versement unique
        private string GenererNumeroVersement()
        {
            Random random = new Random();
            int numero = random.Next(1, 10000);
            return "241112V" + numero.ToString("D4");
        }

        // Remplir le reçu dans finance.xlsx
        public void RemplirRecu()
        {
            string userDownloadsPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + @"\Downloads\students";
            string financeFilePath = Path.Combine(userDownloadsPath, "finance.xlsx");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage(new FileInfo(financeFilePath)))
            {
                // Accède à Feuil1 et Feuil2
                var sheet1 = package.Workbook.Worksheets["Feuil1"];
                var sheet2 = package.Workbook.Worksheets["Feuil2"];

                // Trouver la dernière ligne utilisée dans Feuil1
                int lastRow = sheet1.Dimension.End.Row;

                // Récupérer les informations de la dernière transaction dans Feuil1
                string numeroFacture = sheet1.Cells[lastRow, 1].Text; // Numéro de la facture (colonne 1)
                string matricule = sheet1.Cells[lastRow, 2].Text; // Matricule (colonne 2)
                string nomPrenom = sheet1.Cells[lastRow, 3].Text + " " + sheet1.Cells[lastRow, 4].Text; // Nom et Prénom (colonnes 3 et 4)
                string montantPaye = sheet1.Cells[lastRow, 5].Text; // Montant payé (colonne 5)
                string reste = sheet1.Cells[lastRow, 6].Text; // Montant restant (colonne 6)

                // Remplir Feuil2 avec ces informations
                sheet2.Cells["D5"].Value = numeroFacture; // Numéro de la facture
                sheet2.Cells["D7"].Value = nomPrenom; // Nom et Prénom
                sheet2.Cells["D10"].Value = matricule; // Matricule de l'étudiant
                sheet2.Cells["D22"].Value = montantPaye; // Montant payé
                sheet2.Cells["D24"].Value = reste; // Reste à payer

                // Sauvegarder les modifications dans le fichier Excel
                package.Save();
            }

            MessageBox.Show("Les informations ont été mises à jour dans Feuil2.");
        }

        public static void SendEmailWithInvoice(System.Windows.Forms.TextBox textBox1) // Spécifie System.Windows.Forms.TextBox
        {
            try
            {
                // Chemin vers le répertoire de téléchargements de l'utilisateur et sous-dossier "students/recu"
                string userDownloadsPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + @"\Downloads\students";
                string pdfDirectory = Path.Combine(userDownloadsPath, "recu");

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
                string csvFilePath = Path.Combine(userDownloadsPath, "data.csv");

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

                // Vérifier si le dossier "recu" contient des fichiers PDF
                string[] pdfFiles = Directory.GetFiles(pdfDirectory, "*.pdf");
                if (pdfFiles.Length == 0)
                {
                    MessageBox.Show("Aucun fichier PDF trouvé dans le dossier 'recu'.");
                    return;
                }

                // Récupérer le fichier PDF le plus récent
                string latestPdf = pdfFiles.OrderByDescending(f => File.GetCreationTime(f)).First();

                // Préparer le contenu de l'email
                string emailContent = "Bonjour,\n\nVeuillez trouver ci-joint le reçu de paiement. Merci pour votre confiance.\n\nCordialement,\n Free Palestine";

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


        private void rjButton5_Click_1(object sender, EventArgs e)
        {
            MettreAJourReste();
            EnregistrerTransaction();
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
            // Message de confirmation
            MessageBox.Show("Exportation de Feuil2 en PDF terminée et enregistrée dans le dossier 'recu' !");
            //email
            // Appelle la fonction SendEmailWithInvoice en passant textBox1
            SendEmailWithInvoice(textBox1);

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Vérifier si un élément est sélectionné dans le comboBox
            if (comboBox1.SelectedItem != null)
            {
                // Récupérer le matricule de l'élément sélectionné
                StudentRecord selectedStudent = (StudentRecord)comboBox1.SelectedItem;

                // Afficher le matricule dans textBox1
                textBox1.Text = selectedStudent.Matricule;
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

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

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

        private void AddMoney_Load(object sender, EventArgs e)
        {

        }
    }


    // Classe pour stocker les informations des étudiants
    public class StudentRecord
    {
        public string Matricule { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }

        public string DisplayText => $"{Nom} {Prenom} ({Matricule})";
    }
}
