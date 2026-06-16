using SistemaPOS.Datos;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace SistemaPOS
{
    public partial class CelularesWindow : Window
    {
        public CelularesWindow()
        {
            InitializeComponent();
            CargarCelulares();
        }

        private void CargarCelulares()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var celulares = db.Celulares.ToList();
                    dgCelulares.ItemsSource = celulares;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar celulares: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnNuevoCelular_Click(object sender, RoutedEventArgs e)
        {
            CelularWindow celularWindow = new CelularWindow();
            celularWindow.ShowDialog();
            CargarCelulares();
        }

        private void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            if (dgCelulares.SelectedItem == null)
            {
                MessageBox.Show("Por favor seleccione un celular para editar.",
                    "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var celular = (Modelos.Celular)dgCelulares.SelectedItem;
            CelularWindow celularWindow = new CelularWindow(celular);
            celularWindow.ShowDialog();
            CargarCelulares();
        }

        private void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            if (dgCelulares.SelectedItem == null)
            {
                MessageBox.Show("Por favor seleccione un celular para eliminar.",
                    "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var celular = (Modelos.Celular)dgCelulares.SelectedItem;
            var resultado = MessageBox.Show(
                $"¿Está seguro que desea eliminar el celular '{celular.Marca} {celular.Modelo}'?",
                "Confirmar Eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Yes)
            {
                try
                {
                    using (var db = new AppDbContext())
                    {
                        var celularAEliminar = db.Celulares.Find(celular.Id);
                        if (celularAEliminar != null)
                        {
                            db.Celulares.Remove(celularAEliminar);
                            db.SaveChanges();
                            MessageBox.Show("Celular eliminado correctamente.",
                                "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                            CargarCelulares();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar: {ex.Message}",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnVolver_Click(object sender, RoutedEventArgs e)
        {
            MainWindow menuPrincipal = new MainWindow();
            menuPrincipal.Show();
            this.Close();
        }
    }
}