using SistemaPOS.Datos;
using SistemaPOS.Modelos;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SistemaPOS
{
    public partial class CajaWindow : Window
    {
        private Caja _cajaHoy;

        public CajaWindow()
        {
            InitializeComponent();
            InicializarCaja();
        }

        private void InicializarCaja()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    string hoy = DateTime.Today.ToString("yyyy-MM-dd");
                    _cajaHoy = db.Cajas.FirstOrDefault(c => c.Fecha == hoy);

                    if (_cajaHoy == null)
                    {
                        ActualizarUI(false);
                    }
                    else
                    {
                        ActualizarResumen();
                        CargarGastos();
                        ActualizarUI(_cajaHoy.Estado == "ABIERTA");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al inicializar caja: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ActualizarUI(bool cajaAbierta)
        {
            btnAbrirCaja.IsEnabled = !cajaAbierta;
            btnCerrarCaja.IsEnabled = cajaAbierta;

            txtConcepto.IsEnabled = cajaAbierta;
            txtMonto.IsEnabled = cajaAbierta;

            double opacidad = cajaAbierta ? 1.0 : 0.5;
            txtConcepto.Opacity = opacidad;
            txtMonto.Opacity = opacidad;
        }

        private void ActualizarResumen()
        {
            if (_cajaHoy == null) return;

            string formato = "${0:N0}";
            CultureInfo cultura = new CultureInfo("es-CO");

            txtBase.Text = string.Format(cultura, formato, _cajaHoy.BaseInicial);
            txtVentas.Text = string.Format(cultura, formato, _cajaHoy.TotalVentasEfectivo);
            txtGastos.Text = string.Format(cultura, formato, _cajaHoy.TotalGastos);

            decimal totalEsperado = _cajaHoy.BaseInicial + _cajaHoy.TotalVentasEfectivo - _cajaHoy.TotalGastos;
            txtTotal.Text = string.Format(cultura, formato, totalEsperado);
        }

        private void CargarGastos()
        {
            if (_cajaHoy == null) return;

            using (var db = new AppDbContext())
            {
                var gastos = db.Gastos.Where(g => g.CajaId == _cajaHoy.Id).ToList();
                dgGastos.ItemsSource = gastos;
            }
        }

        private void TxtConcepto_GotFocus(object sender, RoutedEventArgs e) => txtPlaceholderConcepto.Visibility = Visibility.Hidden;
        private void TxtConcepto_LostFocus(object sender, RoutedEventArgs e) { if (string.IsNullOrWhiteSpace(txtConcepto.Text)) txtPlaceholderConcepto.Visibility = Visibility.Visible; }
        private void TxtMonto_GotFocus(object sender, RoutedEventArgs e) => txtPlaceholderMonto.Visibility = Visibility.Hidden;
        private void TxtMonto_LostFocus(object sender, RoutedEventArgs e) { if (string.IsNullOrWhiteSpace(txtMonto.Text)) txtPlaceholderMonto.Visibility = Visibility.Visible; }

        private void BtnAbrirCaja_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new InputDialogWindow("Ingrese la Base Inicial de la caja", "50000");
            if (dialog.ShowDialog() == true)
            {
                string input = dialog.Resultado;

                if (decimal.TryParse(input, NumberStyles.Any, new CultureInfo("es-CO"), out decimal baseInicial))
                {
                    try
                    {
                        using (var db = new AppDbContext())
                        {
                            string hoy = DateTime.Today.ToString("yyyy-MM-dd");
                            _cajaHoy = db.Cajas.FirstOrDefault(c => c.Fecha == hoy);

                            if (_cajaHoy != null)
                            {
                                MessageBox.Show("Ya existe una caja para hoy.", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                                return;
                            }

                            _cajaHoy = new Caja
                            {
                                Fecha = hoy,
                                BaseInicial = baseInicial,
                                Estado = "ABIERTA",
                                FechaApertura = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                            };
                            db.Cajas.Add(_cajaHoy);
                            db.SaveChanges();

                            MessageBox.Show($"Caja abierta exitosamente con base de ${baseInicial:N0}", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                            ActualizarResumen();
                            ActualizarUI(true);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al abrir caja: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Monto inválido.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void BtnAgregarGasto_Click(object sender, RoutedEventArgs e)
        {
            if (_cajaHoy == null)
            {
                MessageBox.Show("Debe abrir la caja primero.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtConcepto.Text) || string.IsNullOrWhiteSpace(txtMonto.Text))
            {
                MessageBox.Show("Complete el concepto y el monto.", "Campos vacíos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (decimal.TryParse(txtMonto.Text, NumberStyles.Any, new CultureInfo("es-CO"), out decimal monto))
            {
                try
                {
                    using (var db = new AppDbContext())
                    {
                        var gasto = new Gasto
                        {
                            CajaId = _cajaHoy.Id,
                            Concepto = txtConcepto.Text.Trim(),
                            Monto = monto,
                            FechaHora = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                        };
                        db.Gastos.Add(gasto);

                        _cajaHoy.TotalGastos += monto;
                        db.Cajas.Update(_cajaHoy);

                        db.SaveChanges();

                        txtConcepto.Clear();
                        txtMonto.Clear();

                        CargarGastos();
                        ActualizarResumen();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al registrar gasto: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Monto inválido.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnCerrarCaja_Click(object sender, RoutedEventArgs e)
        {
            if (_cajaHoy == null)
            {
                MessageBox.Show("No hay caja abierta.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var resultado = MessageBox.Show("¿Está seguro que desea cerrar la caja del día?", "Cerrar Caja", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Yes)
            {
                try
                {
                    using (var db = new AppDbContext())
                    {
                        DateTime inicioDia = DateTime.Today;
                        DateTime finDia = DateTime.Today.AddDays(1);

                        var ventasEfectivoList = db.Ventas
                            .Where(v => v.FechaHora >= inicioDia && v.FechaHora < finDia && v.MetodoPago.Contains("Efectivo"))
                            .Select(v => v.Total)
                            .ToList();
                        decimal ventasEfectivo = ventasEfectivoList.Any() ? ventasEfectivoList.Sum() : 0;

                        _cajaHoy.TotalVentasEfectivo = ventasEfectivo;
                        _cajaHoy.Estado = "CERRADA";
                        _cajaHoy.FechaCierre = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                        db.Cajas.Update(_cajaHoy);
                        db.SaveChanges();

                        decimal totalFinal = _cajaHoy.BaseInicial + _cajaHoy.TotalVentasEfectivo - _cajaHoy.TotalGastos;
                        MessageBox.Show($"Caja cerrada exitosamente.\n\nTotal esperado en caja: ${totalFinal:N0}", "Cierre Exitoso", MessageBoxButton.OK, MessageBoxImage.Information);

                        ActualizarResumen();
                        ActualizarUI(false);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al cerrar caja: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnVolver_Click(object sender, RoutedEventArgs e)
        {
            MainWindow menu = new MainWindow();
            menu.Show();
            this.Close();
        }
    }
}