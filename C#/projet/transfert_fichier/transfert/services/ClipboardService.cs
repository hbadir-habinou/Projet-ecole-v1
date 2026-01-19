using MonProjetPartageFichier.Services;
using System;
using System.Collections.Specialized;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MonProjetPartageFichier.Services
{
    public class ClipboardService : Form
    {
        private const string DossierPartage = @"\\DESKTOP-2UAOUKN\DossierPartage"; // Changez pour le chemin correct de votre dossier

        [DllImport("user32.dll")]
        private static extern bool AddClipboardFormatListener(IntPtr hwnd);

        [DllImport("user32.dll")]
        private static extern bool RemoveClipboardFormatListener(IntPtr hwnd);

        private FileSystemWatcher watcher;

        public ClipboardService()
        {
            if (!Directory.Exists(DossierPartage))
            {
                Directory.CreateDirectory(DossierPartage);
            }

            // Initialiser la surveillance du presse-papiers
            AddClipboardFormatListener(this.Handle);

            // Surveillance du dossier partagé
            watcher = new FileSystemWatcher(DossierPartage)
            {
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite
            };
            watcher.Created += OnNewFileDetected;
            watcher.EnableRaisingEvents = true;
        }

        protected override void WndProc(ref Message m)
        {
            const int WM_CLIPBOARDUPDATE = 0x031D;
            base.WndProc(ref m);

            if (m.Msg == WM_CLIPBOARDUPDATE)
            {
                CopierFichier(); // Méthode pour copier le fichier du presse-papiers vers le dossier partagé
            }
        }

        public void CopierFichier()
        {
            if (Clipboard.ContainsFileDropList())
            {
                var fichiers = Clipboard.GetFileDropList();
                foreach (string fichier in fichiers)
                {
                    string nomFichier = Path.GetFileName(fichier);
                    string destination = Path.Combine(DossierPartage, nomFichier);

                    // Tentatives répétées pour copier le fichier
                    int tentative = 0;
                    bool copieReussie = false;
                    while (!copieReussie && tentative < 5)  // Essayer 5 fois
                    {
                        try
                        {
                            File.Copy(fichier, destination, overwrite: true);
                            copieReussie = true;  // Si la copie réussit, on sort de la boucle
                            Console.WriteLine($"Fichier {nomFichier} copié dans le dossier partagé.");
                        }
                        catch (IOException ex) when ((ex.HResult & 0x0000FFFF) == 32)  // Erreur de fichier utilisé
                        {
                            tentative++;
                            Console.WriteLine($"Tentative {tentative}: Le fichier est utilisé par un autre processus. Nouvelle tentative dans 500 ms.");
                            Thread.Sleep(500);  // Attendre 500 ms avant la prochaine tentative
                        }
                    }

                    if (!copieReussie)
                    {
                        Console.WriteLine($"Échec de la copie du fichier {nomFichier} après plusieurs tentatives.");
                    }
                }
            }
            else
            {
                Console.WriteLine("Aucun fichier dans le presse-papiers.");
            }
        }
//*.'un nouveau fichier est détecté dans le dossier partagé
        private void OnNewFileDetected(object sender, FileSystemEventArgs e)
        {
            Console.WriteLine($"Nouveau fichier détecté : {e.Name}");
            CollerFichier(e.FullPath);  // Appelle la méthode pour coller
        }

        // Méthode pour coller le fichier détecté dans le presse-papiers
        private void CollerFichier(string filePath)
        {
            if (File.Exists(filePath))
            {
                var fileDropList = new StringCollection();
                fileDropList.Add(filePath);

                // Exécuter dans un thread STA pour éviter l'exception
                Thread staThread = new Thread(() =>
                {
                    Clipboard.Clear();  // Nettoyer le presse-papiers pour éviter les conflits
                    Clipboard.SetFileDropList(fileDropList);  // Définir le fichier comme contenu du presse-papiers
                    Console.WriteLine("Fichier ajouté au presse-papiers pour coller.");
                });
                staThread.SetApartmentState(ApartmentState.STA);  // Définit le thread en mode STA
                staThread.Start();
                staThread.Join(); // Assure l'exécution avant la fin du thread principal
            }
            else
            {
                Console.WriteLine("Le fichier à coller n'existe pas.");
            }
        }   

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            RemoveClipboardFormatListener(this.Handle);
            base.OnFormClosed(e);
        }
    }
}



/*using System;
using System.IO;
using System.Windows.Forms;

namespace MonProjetPartageFichier.Services
{
    public class ClipboardService
    {
        private const string DossierPartage = @"\\DESKTOP-2UAOUKN\Users\LELOUCH\OneDrive\Bureau\DossierPartage";
        private FileSystemWatcher watcher;

        public ClipboardService()
        {
            if (!Directory.Exists(DossierPartage))
            {
                Console.WriteLine("Le dossier partagé n'est pas accessible.");
                return;
            }

            watcher = new FileSystemWatcher(DossierPartage)
            {
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite
            };
            watcher.Created += OnNewFileDetected;
            watcher.EnableRaisingEvents = true;
        }

        public void CopierFichier()
        {
            if (Clipboard.ContainsFileDropList())
            {
                var fichiers = Clipboard.GetFileDropList();
                foreach (var fichier in fichiers)
                {
                    string nomFichier = Path.GetFileName(fichier);
                    string destination = Path.Combine(DossierPartage, nomFichier);
                    File.Copy(fichier, destination, overwrite: true);
                    Console.WriteLine($"Fichier {nomFichier} copié dans le dossier partagé.");
                }
            }
            else
            {
                Console.WriteLine("Aucun fichier dans le presse-papiers.");
            }
        }

        private void OnNewFileDetected(object sender, FileSystemEventArgs e)
        {
            Console.WriteLine($"Nouveau fichier détecté : {e.Name}");

            // Placer le fichier dans le presse-papiers de la machine receveuse
            SetClipboardContentFromFile(e.FullPath);
        }

        private void SetClipboardContentFromFile(string filePath)
        {
            if (File.Exists(filePath))
            {
                var fileDropList = new System.Collections.Specialized.StringCollection();
                fileDropList.Add(filePath);
                Clipboard.SetFileDropList(fileDropList);
                Console.WriteLine("Fichier ajouté au presse-papiers de la machine receveuse.");
            }
        }
    }
}
*/