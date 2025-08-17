using CrackBolfer.WebPanel.Forms;
using System.Windows.Forms;

namespace CrackBolfer.WebPanel
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Iniciar o painel principal
            Application.Run(new MainControlPanel());
        }
    }
}
