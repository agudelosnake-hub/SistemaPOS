using System.Windows;
using System.Windows.Input;

namespace SistemaPOS
{
    public partial class ManualWindow : Window
    {
        public ManualWindow()
        {
            InitializeComponent();

            // Permitir cerrar con ESC
            this.KeyDown += ManualWindow_KeyDown;
        }

        private void ManualWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                this.Close();
            }
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}