using MonProjetPartageFichier.Services;
using MonProjetPartageFichier.Services;
using System;
using System.Collections.Specialized;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        Machine machine = new Machine();
        machine.AfficherInfosMachine();

        

       // Console.WriteLine("Surveillance automatique du presse-papiers en cours...");
       // Console.WriteLine("Appuyez sur Ctrl+C pour quitter.");

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        ClipboardService clipboardService = new ClipboardService();
        Application.Run(clipboardService);
    }
}
