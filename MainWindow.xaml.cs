using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace SistemaPOS
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer _timer;

        public MainWindow()
        {
            InitializeComponent();

            // Agregar atajo de teclado F1 para abrir el manual
            this.KeyDown += MainWindow_KeyDown;

            // Iniciar reloj
            IniciarReloj();
        }

        private void IniciarReloj()
        {
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
            _timer.Start();
            ActualizarFechaHora();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            ActualizarFechaHora();
        }

        private void ActualizarFechaHora()
        {
            DateTime ahora = DateTime.Now;

            if (txtFecha != null)
                txtFecha.Text = ahora.ToString("dddd, dd 'de' MMMM 'de' yyyy", new System.Globalization.CultureInfo("es-ES"));

            if (txtHora != null)
                txtHora.Text = ahora.ToString("HH:mm:ss");
        }

        private void MainWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F1)
            {
                BtnManual_Click(sender, e);
            }
        }

        private void BtnVentas_Click(object sender, RoutedEventArgs e)
        {
            VentasWindow ventasWindow = new VentasWindow();
            ventasWindow.Show();
            this.Close();
        }

        private void BtnInventario_Click(object sender, RoutedEventArgs e)
        {
            InventarioWindow inventarioWindow = new InventarioWindow();
            inventarioWindow.Show();
            this.Close();
        }

        private void BtnCaja_Click(object sender, RoutedEventArgs e)
        {
            CajaDiariaWindow cajaWindow = new CajaDiariaWindow();
            cajaWindow.Show();
            this.Close();
        }

        private void BtnGastos_Click(object sender, RoutedEventArgs e)
        {
            CelularesWindow celularesWindow = new CelularesWindow();
            celularesWindow.Show();
            this.Close();
        }

        private void BtnReportes_Click(object sender, RoutedEventArgs e)
        {
            ReportesAvanzadosWindow reportesWindow = new ReportesAvanzadosWindow();
            reportesWindow.Show();
            this.Close();
        }

        private void BtnProveedores_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Módulo de Proveedores - En desarrollo",
                "Proveedores", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnManual_Click(object sender, RoutedEventArgs e)
        {
            ManualWindow manualWindow = new ManualWindow();
            manualWindow.Show();
        }

        private void BtnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            var respuesta = MessageBox.Show("¿Seguro que deseas cerrar sesión?",
                "Salir", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (respuesta == MessageBoxResult.Yes)
            {
                LoginWindow login = new LoginWindow();
                login.Show();
                this.Close();
            }
        }
    }
}