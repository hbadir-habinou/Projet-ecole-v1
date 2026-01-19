using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NetworkScanner
{
    public partial class Form1 : Form
    {
        private Timer clipboardTimer;
        private TcpListener tcpListener;
        private const int Port = 12345;
        private string lastClipboardContent = string.Empty;

        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            listBoxIPs.Items.Clear();
            await ScanNetworkAsync();
            button1.Enabled = true;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await ScanNetworkAsync();

            clipboardTimer = new Timer { Interval = 5000 };
            clipboardTimer.Tick += ClipboardTimer_Tick;
            clipboardTimer.Start();

            StartTcpListener();
        }

        
        private string GetLocalIPAddress()
        {
            foreach (var networkInterface in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (networkInterface.OperationalStatus == OperationalStatus.Up &&
                    networkInterface.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                {
                    foreach (var unicastAddress in networkInterface.GetIPProperties().UnicastAddresses)
                    {
                        if (unicastAddress.Address.AddressFamily == AddressFamily.InterNetwork)
                        {
                            return unicastAddress.Address.ToString();
                        }
                    }
                }
            }

            return null;
        }
        private async Task ScanNetworkAsync()
        {
            string localIP = GetLocalIPAddress();
            if (string.IsNullOrEmpty(localIP))
            {
                MessageBox.Show("Impossible de détecter l'adresse IP locale.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                PingReply reply = await ping.SendPingAsync(ip, 1000);
                if (reply.Status == IPStatus.Success)
                {
                    Invoke(new Action(() => listBoxIPs.Items.Add(ip)));
                }
            }
            catch
            {
                // Ignorer les erreurs
            }
        }

        private void ClipboardTimer_Tick(object sender, EventArgs e)
        {
            CheckClipboardContent();
        }

        private void CheckClipboardContent()
        {
            try
            {
                if (Clipboard.ContainsText())
                {
                    string text = Clipboard.GetText();
                    if (text != lastClipboardContent)
                    {
                        lastClipboardContent = text;
                        listBox1.Items.Add($"Texte détecté : {text}");
                        BroadcastClipboardContent(text, false);
                    }
                }
                else if (Clipboard.ContainsFileDropList())
                {
                    var files = Clipboard.GetFileDropList();
                    if (files.Count > 0)
                    {
                        string filePath = files[0];
                        listBox1.Items.Add($"Fichier détecté : {filePath}");
                        BroadcastFile(filePath);
                    }
                }
            }
            catch (Exception ex)
            {
                listBox1.Items.Add($"Erreur : {ex.Message}");
            }
        }

        private void BroadcastClipboardContent(string content, bool isFile)
        {
            foreach (string ip in listBoxIPs.Items)
            {
                if (ip != GetLocalIPAddress())
                {
                    SendClipboardContentToIP(ip, content, isFile);
                }
            }
        }

        private void SendClipboardContentToIP(string ip, string content, bool isFile)
        {
            try
            {
                using (TcpClient client = new TcpClient(ip, Port))
                using (NetworkStream stream = client.GetStream())
                {
                    string message = isFile ? $"FILE_CONTENT:{content}" : content;
                    byte[] data = Encoding.UTF8.GetBytes(message);
                    stream.Write(data, 0, data.Length);
                }
            }
            catch (Exception ex)
            {
                listBox1.Items.Add($"Erreur envoi à {ip} : {ex.Message}");
            }
        }

        private void BroadcastFile(string filePath)
        {
            foreach (string ip in listBoxIPs.Items)
            {
                if (ip != GetLocalIPAddress())
                {
                    SendFileToIP(ip, filePath);
                }
            }
        }

        private void SendFileToIP(string ip, string filePath)
        {
            try
            {
                using (TcpClient client = new TcpClient(ip, Port))
                using (NetworkStream stream = client.GetStream())
                {
                    string fileName = Path.GetFileName(filePath);
                    byte[] fileData = File.ReadAllBytes(filePath);

                    string header = $"FILE:{fileName}:{fileData.Length}:";
                    byte[] headerBytes = Encoding.UTF8.GetBytes(header);

                    stream.Write(headerBytes, 0, headerBytes.Length);
                    stream.Write(fileData, 0, fileData.Length);
                }
            }
            catch (Exception ex)
            {
               // listBox1.Items.Add($"Erreur envoi fichier à {ip} : {ex.Message}");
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
                byte[] buffer = new byte[1024];
                int bytesRead;
                using (MemoryStream ms = new MemoryStream())
                {
                    while ((bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                    {
                        ms.Write(buffer, 0, bytesRead);
                    }

                    byte[] receivedData = ms.ToArray();
                    string header = Encoding.UTF8.GetString(receivedData);

                    if (header.StartsWith("FILE:"))
                    {
                        int headerEndIndex = header.IndexOf(':', header.IndexOf(':', header.IndexOf(':') + 1) + 1) + 1;
                        string[] parts = header.Substring(0, headerEndIndex).Split(':');
                        string fileName = parts[1];
                        int fileLength = int.Parse(parts[2]);

                        byte[] fileData = receivedData.Skip(headerEndIndex).ToArray();

                        if (fileData.Length != fileLength)
                        {
                            listBox1.Items.Add($"Erreur : taille du fichier reçue incorrecte pour {fileName}.");
                            return;
                        }

                        string downloadsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", "reception");
                        Directory.CreateDirectory(downloadsPath);
                        string filePath = Path.Combine(downloadsPath, fileName);

                        File.WriteAllBytes(filePath, fileData);

                        Invoke(new Action(() => listBox1.Items.Add($"Fichier reçu : {filePath}")));
                        Invoke(new Action(() =>
                        {
                            Clipboard.SetFileDropList(new System.Collections.Specialized.StringCollection { filePath });
                        }));
                    }
                    else
                    {
                        Invoke(new Action(() =>
                        {
                            listBox1.Items.Add($"Texte reçu : {header}");
                            Clipboard.SetText(header);
                        }));
                    }
                }
            }
        }

        private async void button1_Click_1(object sender, EventArgs e)
        {
            button1.Enabled = false;
            listBoxIPs.Items.Clear();
            await ScanNetworkAsync();
            button1.Enabled = true;
        }
    }
}
