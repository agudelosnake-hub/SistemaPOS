using System.Globalization;
using System.Threading;
using System.Windows;

namespace SistemaPOS
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // Configurar cultura colombiana para toda la aplicación
            CultureInfo culturaColombia = new CultureInfo("es-CO");
            Thread.CurrentThread.CurrentCulture = culturaColombia;
            Thread.CurrentThread.CurrentUICulture = culturaColombia;

            base.OnStartup(e);
        }
    }
}