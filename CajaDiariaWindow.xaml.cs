using SistemaPOS.Datos;
using SistemaPOS.Modelos;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace SistemaPOS
{
    public partial class CajaDiariaWindow : Window
    {
        private Caja? _cajaHoy;

        // Colores originales de las tarjetas
        private SolidColorBrush colorBase = new SolidColorBrush(Color.FromRgb(23, 162, 184));
        private SolidColorBrush colorVentas = new SolidColorBrush(Color.FromRgb(40, 167, 69));
        private SolidColorBrush colorGastos = new SolidColorBrush(Color.FromRgb(220, 53, 69));
        private SolidColorBrush colorTransferencias = new SolidColorBrush(Color.FromRgb(253, 126, 20));
        private SolidColorBrush colorTotal = new SolidColorBrush(Color.FromRgb(111, 66, 193));
        private SolidColorBrush colorParpadeo = new SolidColorBrush(Color.FromRgb(40, 255, 80));

        public CajaDiariaWindow()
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
                        txtEstadoCaja.Text = "Caja Cerrada - Sin abrir";
                        txtEstadoCaja.Foreground = Brushes.Gray;

                        string formato = "${0:N0}";
                        CultureInfo cultura = new CultureInfo("es-CO");
                        txtBase.Text = string.Format(cultura, formato, 0);
                        txtVentas.Text = string.Format(cultura, formato, 0);
                        txtGastos.Text = string.Format(cultura, formato, 0);
                        txtTransferencias.Text = string.Format(cultura, formato, 0);
                        txtTotal.Text = string.Format(cultura, formato, 0);
                    }
                    else
                    {
                        bool estaAbierta = _cajaHoy.Estado == "ABIERTA";
                        ActualizarUI(estaAbierta);

                        txtEstadoCaja.Text = estaAbierta ? "Caja ABIERTA" : "Caja CERRADA";
                        txtEstadoCaja.Foreground = estaAbierta ? Brushes.Green : Brushes.Red;

                        if (_cajaHoy.FechaApertura != null)
                            txtFechaApertura.Text = _cajaHoy.FechaApertura;

                        if (_cajaHoy.FechaCierre != null)
                            txtFechaCierre.Text = _cajaHoy.FechaCierre;

                        txtBaseInicialDisplay.Text = string.Format(new CultureInfo("es-CO"), "${0:N0}", _cajaHoy.BaseInicial);

                        CalcularTotalesTiempoReal();
                        CargarGastos();
                        CargarVentas();
                        CargarPagosElectronicos();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al inicializar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CalcularTotalesTiempoReal()
        {
            if (_cajaHoy == null) return;

            using (var db = new AppDbContext())
            {
                DateTime inicioDia = DateTime.Today;
                DateTime finDia = DateTime.Today.AddDays(1);

                var ventasEfectivoList = db.Ventas
                    .Where(v => v.FechaHora >= inicioDia && v.FechaHora < finDia && v.MetodoPago.Contains("Efectivo"))
                    .Select(v => v.Total)
                    .ToList();
                decimal ventasEfectivo = ventasEfectivoList.Any() ? ventasEfectivoList.Sum() : 0;

                var ventasOtrosList = db.Ventas
                    .Where(v => v.FechaHora >= inicioDia && v.FechaHora < finDia && !v.MetodoPago.Contains("Efectivo"))
                    .Select(v => v.Total)
                    .ToList();
                decimal ventasOtros = ventasOtrosList.Any() ? ventasOtrosList.Sum() : 0;

                string formato = "${0:N0}";
                CultureInfo cultura = new CultureInfo("es-CO");

                txtBase.Text = string.Format(cultura, formato, _cajaHoy.BaseInicial);
                txtVentas.Text = string.Format(cultura, formato, ventasEfectivo);
                txtGastos.Text = string.Format(cultura, formato, _cajaHoy.TotalGastos);
                txtTransferencias.Text = string.Format(cultura, formato, ventasOtros);

                // Total en Caja = Base + Ventas Efectivo + Transferencias Ingresadas - Gastos
                decimal totalCaja = _cajaHoy.BaseInicial + ventasEfectivo + _cajaHoy.TotalTransferenciasIngresadas - _cajaHoy.TotalGastos;
                txtTotal.Text = string.Format(cultura, formato, totalCaja);
            }
        }

        private void ParpadearTarjetas()
        {
            var tarjetas = new Border[] { cardBase, cardVentas, cardGastos, cardTransferencias, cardTotal };
            var coloresOriginales = new SolidColorBrush[] { colorBase, colorVentas, colorGastos, colorTransferencias, colorTotal };

            var timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(300);
            int parpadeoCount = 0;

            timer.Tick += (s, e) =>
            {
                if (parpadeoCount % 2 == 0)
                {
                    // Cambiar a verde brillante
                    foreach (var tarjeta in tarjetas)
                    {
                        tarjeta.Background = colorParpadeo;
                    }
                }
                else
                {
                    // Restaurar colores originales
                    for (int i = 0; i < tarjetas.Length; i++)
                    {
                        tarjetas[i].Background = coloresOriginales[i];
                    }
                }

                parpadeoCount++;

                // Detener después de 2 parpadeos (1.2 segundos total)
                if (parpadeoCount >= 4)
                {
                    timer.Stop();
                    // Asegurar que queden en color original
                    for (int i = 0; i < tarjetas.Length; i++)
                    {
                        tarjetas[i].Background = coloresOriginales[i];
                    }
                }
            };

            timer.Start();
        }

        private void ActualizarUI(bool cajaAbierta)
        {
            btnAbrirCaja.IsEnabled = !cajaAbierta;
            btnCerrarCaja.IsEnabled = cajaAbierta;

            txtConceptoGasto.IsEnabled = cajaAbierta;
            txtMontoGasto.IsEnabled = cajaAbierta;
        }

        private void CargarGastos()
        {
            if (_cajaHoy == null) return;

            using (var db = new AppDbContext())
            {
                var gastos = db.Gastos
                    .Where(g => g.CajaId == _cajaHoy.Id)
                    .OrderByDescending(g => g.FechaHora)
                    .ToList();
                dgGastos.ItemsSource = gastos;
            }
        }

        private void CargarVentas()
        {
            using (var db = new AppDbContext())
            {
                DateTime inicioDia = DateTime.Today;
                DateTime finDia = DateTime.Today.AddDays(1);

                var ventas = db.Ventas
                    .Where(v => v.FechaHora >= inicioDia && v.FechaHora < finDia)
                    .OrderByDescending(v => v.FechaHora)
                    .ToList();

                var ventasConResumen = new System.Collections.Generic.List<VentaConResumen>();

                foreach (var venta in ventas)
                {
                    var detalles = db.DetalleVentas
                        .Where(d => d.VentaId == venta.Id)
                        .Join(db.Productos,
                              d => d.ProductoId,
                              p => p.Id,
                              (d, p) => new { p.Nombre, d.Cantidad, d.PrecioUnitario })
                        .ToList();

                    string resumen = string.Join(", ", detalles.Select(d => $"{d.Cantidad}x {d.Nombre}"));

                    ventasConResumen.Add(new VentaConResumen
                    {
                        Id = venta.Id,
                        FechaHora = venta.FechaHora,
                        MetodoPago = venta.MetodoPago,
                        Subtotal = venta.Subtotal,
                        Descuento = venta.Descuento,
                        Total = venta.Total,
                        ResumenProductos = resumen
                    });
                }

                dgVentas.ItemsSource = ventasConResumen;
            }
        }

        private void CargarPagosElectronicos()
        {
            using (var db = new AppDbContext())
            {
                DateTime inicioDia = DateTime.Today;
                DateTime finDia = DateTime.Today.AddDays(1);

                // FILTRO NUEVO: Solo trae los que NO han sido ingresados a caja
                var ventasElectronicas = db.Ventas
                    .Where(v => v.FechaHora >= inicioDia &&
                                v.FechaHora < finDia &&
                                !v.MetodoPago.Contains("Efectivo") &&
                                !v.IngresadoACaja)
                    .OrderBy(v => v.FechaHora)
                    .ToList();

                var pagosConResumen = new System.Collections.Generic.List<VentaConResumen>();

                foreach (var venta in ventasElectronicas)
                {
                    var detalles = db.DetalleVentas
                        .Where(d => d.VentaId == venta.Id)
                        .Join(db.Productos,
                              d => d.ProductoId,
                              p => p.Id,
                              (d, p) => new { p.Nombre, d.Cantidad, d.PrecioUnitario })
                        .ToList();

                    string resumen = string.Join(", ", detalles.Select(d => $"{d.Cantidad}x {d.Nombre}"));

                    pagosConResumen.Add(new VentaConResumen
                    {
                        Id = venta.Id,
                        FechaHora = venta.FechaHora,
                        MetodoPago = venta.MetodoPago,
                        Subtotal = venta.Subtotal,
                        Descuento = venta.Descuento,
                        Total = venta.Total,
                        ResumenProductos = resumen,
                        Seleccionado = false
                    });
                }

                dgPagosElectronicos.ItemsSource = pagosConResumen;
            }
        }

        private void CargarDetalleVenta(int ventaId, DataGrid dataGrid)
        {
            using (var db = new AppDbContext())
            {
                var detalle = db.DetalleVentas
                    .Where(d => d.VentaId == ventaId)
                    .Join(db.Productos,
                          d => d.ProductoId,
                          p => p.Id,
                          (d, p) => new DetalleVentaDTO
                          {
                              ProductoNombre = p.Nombre,
                              Cantidad = d.Cantidad,
                              PrecioUnitario = d.PrecioUnitario,
                              Subtotal = d.Subtotal
                          })
                    .ToList();
                dataGrid.ItemsSource = detalle;
            }
        }

        private void TxtConceptoGasto_GotFocus(object sender, RoutedEventArgs e) => txtPlaceholderConcepto.Visibility = Visibility.Hidden;
        private void TxtConceptoGasto_LostFocus(object sender, RoutedEventArgs e) { if (string.IsNullOrWhiteSpace(txtConceptoGasto.Text)) txtPlaceholderConcepto.Visibility = Visibility.Visible; }
        private void TxtMontoGasto_GotFocus(object sender, RoutedEventArgs e) => txtPlaceholderMonto.Visibility = Visibility.Hidden;
        private void TxtMontoGasto_LostFocus(object sender, RoutedEventArgs e) { if (string.IsNullOrWhiteSpace(txtMontoGasto.Text)) txtPlaceholderMonto.Visibility = Visibility.Visible; }

        private void DgVentas_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgVentas.SelectedItem != null)
            {
                var venta = (VentaConResumen)dgVentas.SelectedItem;
                CargarDetalleVenta(venta.Id, dgDetalleVenta);
            }
        }

        private void DgReporteVentas_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgReporteVentas.SelectedItem != null)
            {
                var venta = (VentaConResumen)dgReporteVentas.SelectedItem;
                CargarDetalleVenta(venta.Id, dgReporteDetalleVenta);
            }
        }

        private void BtnSeleccionarTodas_Click(object sender, RoutedEventArgs e)
        {
            if (dgPagosElectronicos.ItemsSource == null) return;

            var pagos = dgPagosElectronicos.ItemsSource as System.Collections.Generic.List<VentaConResumen>;
            if (pagos == null) return;

            foreach (var pago in pagos)
            {
                pago.Seleccionado = true;
            }

            dgPagosElectronicos.Items.Refresh();
        }

        private void BtnDeseleccionarTodas_Click(object sender, RoutedEventArgs e)
        {
            if (dgPagosElectronicos.ItemsSource == null) return;

            var pagos = dgPagosElectronicos.ItemsSource as System.Collections.Generic.List<VentaConResumen>;
            if (pagos == null) return;

            foreach (var pago in pagos)
            {
                pago.Seleccionado = false;
            }

            dgPagosElectronicos.Items.Refresh();
        }

        private void BtnIngresarACaja_Click(object sender, RoutedEventArgs e)
        {
            if (dgPagosElectronicos.ItemsSource == null)
            {
                MessageBox.Show("No hay pagos electrónicos pendientes.", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var pagos = dgPagosElectronicos.ItemsSource as System.Collections.Generic.List<VentaConResumen>;
            if (pagos == null) return;

            var pagosSeleccionados = pagos.Where(p => p.Seleccionado).ToList();

            if (pagosSeleccionados.Count == 0)
            {
                MessageBox.Show("No ha seleccionado ningún pago para ingresar a caja.", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            decimal totalIngresar = pagosSeleccionados.Sum(p => p.Total);

            var resultado = MessageBox.Show(
                $"¿Está seguro que desea ingresar {pagosSeleccionados.Count} pago(s) electrónico(s) a la caja?\n\n" +
                $"Total a ingresar: ${totalIngresar:N0}\n\n" +
                "Estos pagos desaparecerán de la lista de pendientes.",
                "Confirmar Ingreso", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Yes)
            {
                try
                {
                    using (var db = new AppDbContext())
                    {
                        if (_cajaHoy == null)
                        {
                            MessageBox.Show("No hay caja abierta.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        // 1. Actualizar el total en la Caja
                        _cajaHoy.TotalTransferenciasIngresadas += totalIngresar;
                        db.Cajas.Update(_cajaHoy);

                        // 2. MARCAR LAS VENTAS COMO INGRESADAS (Para que no aparezcan más)
                        foreach (var pago in pagosSeleccionados)
                        {
                            var ventaDB = db.Ventas.Find(pago.Id);
                            if (ventaDB != null)
                            {
                                ventaDB.IngresadoACaja = true;
                            }
                        }

                        db.SaveChanges();

                        MessageBox.Show(
                            $"✓ Pagos electrónicos ingresados correctamente.\n\n" +
                            $"Total ingresado: ${totalIngresar:N0}\n" +
                            $"Total transferencias ingresadas hoy: ${_cajaHoy.TotalTransferenciasIngresadas:N0}",
                            "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

                        // 3. Recargar la lista (Los ingresados desaparecerán automáticamente)
                        CargarPagosElectronicos();

                        // 4. Actualizar totales de arriba
                        CalcularTotalesTiempoReal();
                        ParpadearTarjetas();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al ingresar pagos: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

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

                            txtEstadoCaja.Text = "Caja ABIERTA";
                            txtEstadoCaja.Foreground = Brushes.Green;
                            txtFechaApertura.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            txtBaseInicialDisplay.Text = string.Format(new CultureInfo("es-CO"), "${0:N0}", baseInicial);

                            ActualizarUI(true);
                            CalcularTotalesTiempoReal();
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

            if (string.IsNullOrWhiteSpace(txtConceptoGasto.Text) || string.IsNullOrWhiteSpace(txtMontoGasto.Text))
            {
                MessageBox.Show("Complete el concepto y el monto.", "Campos vacíos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (decimal.TryParse(txtMontoGasto.Text, NumberStyles.Any, new CultureInfo("es-CO"), out decimal monto))
            {
                try
                {
                    using (var db = new AppDbContext())
                    {
                        var gasto = new Gasto
                        {
                            CajaId = _cajaHoy.Id,
                            Concepto = txtConceptoGasto.Text.Trim(),
                            Monto = monto,
                            FechaHora = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                        };
                        db.Gastos.Add(gasto);

                        _cajaHoy.TotalGastos += monto;
                        db.Cajas.Update(_cajaHoy);

                        db.SaveChanges();

                        txtConceptoGasto.Clear();
                        txtMontoGasto.Clear();

                        CargarGastos();
                        CalcularTotalesTiempoReal();
                        ParpadearTarjetas();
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

                        var ventasOtrosList = db.Ventas
                            .Where(v => v.FechaHora >= inicioDia && v.FechaHora < finDia && !v.MetodoPago.Contains("Efectivo"))
                            .Select(v => v.Total)
                            .ToList();
                        decimal ventasOtros = ventasOtrosList.Any() ? ventasOtrosList.Sum() : 0;

                        _cajaHoy.TotalVentasEfectivo = ventasEfectivo;
                        _cajaHoy.Estado = "CERRADA";
                        _cajaHoy.FechaCierre = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                        db.Cajas.Update(_cajaHoy);
                        db.SaveChanges();

                        decimal totalFinal = _cajaHoy.BaseInicial + _cajaHoy.TotalVentasEfectivo + _cajaHoy.TotalTransferenciasIngresadas - _cajaHoy.TotalGastos;

                        MessageBox.Show(
                            $"Caja cerrada exitosamente.\n\n" +
                            $"Base Inicial: ${_cajaHoy.BaseInicial:N0}\n" +
                            $"Ventas Efectivo: ${ventasEfectivo:N0}\n" +
                            $"Pagos Electrónicos: ${ventasOtros:N0}\n" +
                            $"Transferencias Ingresadas: ${_cajaHoy.TotalTransferenciasIngresadas:N0}\n" +
                            $"Total Gastos: ${_cajaHoy.TotalGastos:N0}\n" +
                            $"─────────────────\n" +
                            $"TOTAL EN CAJA: ${totalFinal:N0}",
                            "Cierre Exitoso", MessageBoxButton.OK, MessageBoxImage.Information);

                        txtEstadoCaja.Text = "Caja CERRADA";
                        txtEstadoCaja.Foreground = Brushes.Red;
                        txtFechaCierre.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                        ActualizarUI(false);
                        CalcularTotalesTiempoReal();
                        CargarVentas();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al cerrar caja: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnActualizar_Click(object sender, RoutedEventArgs e)
        {
            InicializarCaja();
            CargarVentas();
            CargarGastos();
            CargarPagosElectronicos();
            ParpadearTarjetas();
        }

        private void BtnGenerarReporte_Click(object sender, RoutedEventArgs e)
        {
            if (_cajaHoy == null)
            {
                MessageBox.Show("No hay caja registrada para hoy.", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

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

                    var ventasOtrosList = db.Ventas
                        .Where(v => v.FechaHora >= inicioDia && v.FechaHora < finDia && !v.MetodoPago.Contains("Efectivo"))
                        .Select(v => v.Total)
                        .ToList();
                    decimal ventasOtros = ventasOtrosList.Any() ? ventasOtrosList.Sum() : 0;

                    rptBaseInicial.Text = string.Format(new CultureInfo("es-CO"), "${0:N0}", _cajaHoy.BaseInicial);
                    rptVentasEfectivo.Text = string.Format(new CultureInfo("es-CO"), "${0:N0}", ventasEfectivo);
                    rptVentasOtros.Text = string.Format(new CultureInfo("es-CO"), "${0:N0}", ventasOtros);
                    rptGastos.Text = string.Format(new CultureInfo("es-CO"), "${0:N0}", _cajaHoy.TotalGastos);
                    rptTransferenciasIngresadas.Text = string.Format(new CultureInfo("es-CO"), "${0:N0}", _cajaHoy.TotalTransferenciasIngresadas);

                    decimal totalCaja = _cajaHoy.BaseInicial + ventasEfectivo + _cajaHoy.TotalTransferenciasIngresadas - _cajaHoy.TotalGastos;
                    rptTotalCaja.Text = string.Format(new CultureInfo("es-CO"), "${0:N0}", totalCaja);

                    var ventas = db.Ventas
                        .Where(v => v.FechaHora >= inicioDia && v.FechaHora < finDia)
                        .OrderBy(v => v.FechaHora)
                        .ToList();

                    var ventasConResumen = new System.Collections.Generic.List<VentaConResumen>();

                    foreach (var venta in ventas)
                    {
                        var detalles = db.DetalleVentas
                            .Where(d => d.VentaId == venta.Id)
                            .Join(db.Productos,
                                  d => d.ProductoId,
                                  p => p.Id,
                                  (d, p) => new { p.Nombre, d.Cantidad, d.PrecioUnitario })
                            .ToList();

                        string resumen = string.Join(", ", detalles.Select(d => $"{d.Cantidad}x {d.Nombre}"));

                        ventasConResumen.Add(new VentaConResumen
                        {
                            Id = venta.Id,
                            FechaHora = venta.FechaHora,
                            MetodoPago = venta.MetodoPago,
                            Subtotal = venta.Subtotal,
                            Descuento = venta.Descuento,
                            Total = venta.Total,
                            ResumenProductos = resumen
                        });
                    }

                    dgReporteVentas.ItemsSource = ventasConResumen;

                    var tabControl = FindChild<TabControl>(this);
                    if (tabControl != null)
                        tabControl.SelectedIndex = 3;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar reporte: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnVolver_Click(object sender, RoutedEventArgs e)
        {
            MainWindow menu = new MainWindow();
            menu.Show();
            this.Close();
        }

        private static T? FindChild<T>(DependencyObject parent) where T : DependencyObject
        {
            if (parent == null) return null;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T typedChild)
                    return typedChild;

                var childOfChild = FindChild<T>(child);
                if (childOfChild != null)
                    return childOfChild;
            }
            return null;
        }
    }

    public class DetalleVentaDTO
    {
        public string ProductoNombre { get; set; } = "";
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class VentaConResumen
    {
        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
        public string MetodoPago { get; set; } = "";
        public decimal Subtotal { get; set; }
        public decimal Descuento { get; set; }
        public decimal Total { get; set; }
        public string ResumenProductos { get; set; } = "";
        public bool Seleccionado { get; set; } = false;
    }
}