using System;
using System.IO;
using System.Net;

namespace MonProjetPartageFichier.Services
{
    public class Machine
    {
        // Attribut pour stocker le chemin d'accès au dossier partagé
        private const string DossierPartage = @"\\DESKTOP-2UAOUKN\DossierPartage";

        // Nom de la machine et adresse IP locale
        public string Nom { get; private set; }
        public string AdresseIP { get; private set; }

        // Constructeur qui initialise la machine avec son nom et son IP
        public Machine()
        {
            Nom = Environment.MachineName;
            AdresseIP = GetLocalIPAddress();
        }

        // Méthode pour obtenir l'adresse IP locale de la machine
        private string GetLocalIPAddress()
        {
            string localIP = "";
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    localIP = ip.ToString();
                    break;
                }
            }
            return localIP;
        }

        // Méthode pour vérifier si le dossier partagé est accessible
        public bool VerifierAccesDossierPartage()
        {
            return Directory.Exists(DossierPartage);
        }

        // Méthode de test pour afficher les informations de la machine
        public void AfficherInfosMachine()
        {
            Console.WriteLine("Nom de la machine : " + Nom);
            Console.WriteLine("Adresse IP : " + AdresseIP);
            Console.WriteLine("Dossier partagé accessible : " + (VerifierAccesDossierPartage() ? "Oui" : "Non"));
        }
    }
}
