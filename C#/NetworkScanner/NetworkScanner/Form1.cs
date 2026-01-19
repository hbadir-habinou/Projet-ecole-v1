using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.NetworkInformation;
using Microsoft.Toolkit.Uwp.Notifications; // Correct import pour Toast Notifications

namespace NetworkScanner
{
    public partial class Form1 : Form
    {
        private Timer clipboardTimer;
        private const int WM_CLIPBOARDUPDATE = 0x031D;
        private TcpListener tcpListener; // Serveur TCP pour la réception
        private const int Port = 12345; // Port utilisé pour la communication TCP
        private string lastClipboardContent = string.Empty;  // Variable pour stocker le dernier contenu du presse-papiers

        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            listBoxIPs.Items.Clear(); // Nettoyer les anciennes données
            await ScanNetworkAsync();
            button1.Enabled = true;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await ScanNetworkAsync();

            // Initialisation et démarrage du Timer pour vérifier le presse-papiers toutes les secondes
            clipboardTimer = new Timer();
            clipboardTimer.Interval = 1000; // 1 seconde
            clipboardTimer.Tick += ClipboardTimer_Tick;
            clipboardTimer.Start();

            // Démarrage du serveur TCP pour recevoir les données
            StartTcpListener();
        }

        private async Task ScanNetworkAsync()
        {
            listBoxIPs.Items.Clear();
            string localIP = GetLocalIPAddress();
            if (string.IsNullOrEmpty(localIP))
            {
                MessageBox.Show("Impossible de détecter l'adresse IP locale. Vérifiez votre connexion réseau.",
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string baseIP = localIP.Substring(0, localIP.LastIndexOf('.') + 1);
            List<Task> tasks = new List<Task>();
            for (int i = 1; i < 255; i++)
            {
                string ip = baseIP + i;
                tasks.Add(CheckHostAsync(ip));
            }

            await Task.WhenAll(tasks);

            if (listBoxIPs.Items.Count == 0)
            {
                listBoxIPs.Items.Add("Aucune machine détectée sur le réseau.");
            }
        }

        private async Task CheckHostAsync(string ip)
        {
            try
            {
                Ping ping = new Ping();
                PingReply reply = await ping.SendPingAsync(ip, 200);
                if (reply.Status == IPStatus.Success)
                {
                    Invoke(new Action(() => listBoxIPs.Items.Add(ip)));
                }
            }
            catch (Exception ex)
            {
                // Ignorer les erreurs (erreurs de réseau, timeouts, etc.)
                Console.WriteLine($"Erreur lors du ping de {ip}: {ex.Message}");
            }
        }

        private string GetLocalIPAddress()
        {
            try
            {
                foreach (var networkInterface in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (networkInterface.OperationalStatus == OperationalStatus.Up &&
                        !networkInterface.Description.ToLower().Contains("virtual") &&
                        !networkInterface.Description.ToLower().Contains("vpn") &&
                        networkInterface.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                    {
                        foreach (var unicastAddress in networkInterface.GetIPProperties().UnicastAddresses)
                        {
                            if (unicastAddress.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork &&
                                IsPrivateIP(unicastAddress.Address))
                            {
                                return unicastAddress.Address.ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la détection de l'adresse IP locale : {ex.Message}",
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return null;
        }

        private bool IsPrivateIP(IPAddress ip)
        {
            var bytes = ip.GetAddressBytes();
            return (bytes[0] == 10) ||
                   (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) ||
                   (bytes[0] == 192 && bytes[1] == 168);
        }

        private void ClipboardTimer_Tick(object sender, EventArgs e)
        {
            CheckClipboardContent();
        }

        public void CheckClipboardContent()
        {
            try
            {
                string currentContent = "";

                if (Clipboard.ContainsFileDropList())
                {
                    var files = Clipboard.GetFileDropList();
                    foreach (string file in files)
                    {
                        if (file.StartsWith("fichier_reçu_")) // Vérifier si c'est un fichier envoyé via le réseau
                        {
                            currentContent = "Fichier reçu via le réseau (pas de traitement supplémentaire).";
                        }
                        else
                        {
                            currentContent = $"Fichier détecté : {file}";
                        }
                    }
                }
                else if (Clipboard.ContainsText())
                {
                    string text = Clipboard.GetText();
                    string preview = text.Length > 15 ? text.Substring(0, 15) + "..." : text;
                    currentContent = $"Texte détecté : {preview}";
                }
                else
                {
                    currentContent = "Aucun fichier ou texte détecté dans le presse-papiers.";
                }

                if (currentContent != lastClipboardContent)
                {
                    listBox1.Items.Add(currentContent);
                    lastClipboardContent = currentContent;
                    SendClipboardContent(currentContent);
                }
            }
            catch (Exception ex)
            {
                listBox1.Items.Add($"Erreur : {ex.Message}");
            }
        }

        private void SendClipboardContent(string content)
        {
            string localIP = GetLocalIPAddress();
            foreach (string ip in listBoxIPs.Items)
            {
                if (ip != localIP)
                {
                    if (content.StartsWith("Fichier détecté"))
                    {
                        string filePath = content.Substring("Fichier détecté : ".Length);
                        SendFileToIP(ip, filePath);
                    }
                    else
                    {
                        SendDataToIP(ip, content);
                    }
                }
            }
        }

        private void SendDataToIP(string ip, string content)
        {
            try
            {
                using (TcpClient client = new TcpClient(ip, Port))
                {
                    NetworkStream stream = client.GetStream();
                    byte[] data = Encoding.UTF8.GetBytes(content);
                    stream.Write(data, 0, data.Length);
                    Console.Beep();  // Bip pour signaler que l'envoi est effectué
                    NotifyUser("Fichier envoyé", ip); // Notification de l'envoi
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'envoi à {ip}: {ex.Message}");
            }
        }

        private void SendFileToIP(string ip, string filePath)
        {
            try
            {
                byte[] fileBytes = File.ReadAllBytes(filePath);
                using (TcpClient client = new TcpClient(ip, Port))
                {
                    NetworkStream stream = client.GetStream();

                    // Envoi du fichier "normal", tel quel
                    stream.Write(fileBytes, 0, fileBytes.Length);
                    Console.Beep();  // Bip pour signaler que l'envoi est effectué
                    NotifyUser("Fichier envoyé", ip); // Notification de l'envoi
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'envoi du fichier à {ip}: {ex.Message}");
            }
        }

        private void StartTcpListener()
        {
            tcpListener = new TcpListener(IPAddress.Any, Port);
            tcpListener.Start();
            Task.Run(() => ListenForClients());
        }

        private async Task ListenForClients()
        {
            while (true)
            {
                TcpClient client = await tcpListener.AcceptTcpClientAsync();
                Task.Run(() => HandleClient(client));
            }
        }

        private async Task HandleClient(TcpClient client)
        {
            using (NetworkStream stream = client.GetStream())
            {
                byte[] fileBytes = new byte[1024 * 1024]; // Buffer de 1 Mo
                int bytesRead;
                using (MemoryStream ms = new MemoryStream())
                {
                    while ((bytesRead = await stream.ReadAsync(fileBytes, 0, fileBytes.Length)) > 0)
                    {
                        ms.Write(fileBytes, 0, bytesRead);
                    }

                    string downloadsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
                    string targetFolder = Path.Combine(downloadsFolder, "Reçus");

                    if (!Directory.Exists(targetFolder))
                    {
                        Directory.CreateDirectory(targetFolder);
                    }

                    string receivedFile = Path.Combine(targetFolder, $"fichier_reçu_{DateTime.Now:yyyyMMdd_HHmmss}.dat");

                    // Utilisation de la version synchrone de WriteAllBytes
                    File.WriteAllBytes(receivedFile, ms.ToArray());
                    Console.Beep();  // Bip pour signaler que le fichier a été reçu
                    NotifyUser("Fichier reçu", receivedFile); // Notification du fichier reçu
                }
            }
        }

        private void NotifyUser(string message, string additionalInfo = "")
        {
            // Affichage de la notification dans le coin inférieur droit
            if (!string.IsNullOrEmpty(additionalInfo))
            {
                message += $" : {additionalInfo}";
            }

            new ToastContentBuilder()
                .AddText(message)
                .Show();
        }
    }
}
