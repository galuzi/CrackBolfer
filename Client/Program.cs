using CrackBolfer.Client.Services;
using System.Windows.Forms;

namespace CrackBolfer.Client
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Configurar para não mostrar janela
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Iniciar o serviço principal de forma oculta
            var mainService = new MainService();
            mainService.Start();
            
            // Manter a aplicação rodando
            Application.Run();
        }
    }
}
