using Concessionaria.App.Infra;

namespace Concessionaria.App
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ConfigureDI.Configure();
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmPrincipal());
        }
    }
}
