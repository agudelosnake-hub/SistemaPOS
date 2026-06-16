using ClosedXML.Excel;
using Microsoft.Win32;
using SistemaPOS.Datos;
using SistemaPOS.Modelos;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace SistemaPOS
{
    public partial class ReportesAvanzadosWindow : Window
    {
        private DateTime _fechaInicio;
        private DateTime _fechaFin;
        private System.Collections.Generic.List<ReporteVentaDTO> _datosVentas;
        private System.Collections.Generic.List<ProductoMasVendidoDTO> _datosProductos;

        public ReportesAvanzadosWindow()
        {
            InitializeComponent();
            _datosVentas = new System.Collections.Generic.List<ReporteVentaDTO>();
            _datosProductos = new System.Collections.Generic.List<ProductoMasVendidoDTO>();

            // Establecer fechas por defecto (hoy)
            dpFechaInicio.SelectedDate = DateTime.Today;
            dpFechaFin.SelectedDate = DateTime.Today;

            // Cargar columnas iniciales después de InitializeComponent
            if (dgReporte != null)
            {
                CargarColumnasIniciales();
            }
        }

        private void CargarColumnasIniciales()
        {
            if (dgReporte == null) return;

            dgReporte.Columns.Clear();
            dgReporte.Columns.Add(new DataGridTextColumn { Header = "Fecha", Binding = new System.Windows.Data.Binding("Fecha"), Width = 120 });
            dgReporte.Columns.Add(new DataGridTextColumn { Header = "Hora", Binding = new System.Windows.Data.Binding("Hora"), Width = 80 });
            dgReporte.Columns.Add(new DataGridTextColumn { Header = "Método Pago", Binding = new System.Windows.Data.Binding("MetodoPago"), Width = 120 });
            dgReporte.Columns.Add(new DataGridTextColumn { Header = "Subtotal", Binding = new System.Windows.Data.Binding("SubtotalString"), Width = 100 });
            dgReporte.Columns.Add(new DataGridTextColumn { Header = "Descuento", Binding = new System.Windows.Data.Binding("DescuentoString"), Width = 100 });
            dgReporte.Columns.Add(new DataGridTextColumn { Header = "TOTAL", Binding = new System.Windows.Data.Binding("TotalString"), Width = 100, FontWeight = System.Windows.FontWeights.Bold });
        }

        private void CmbTipoReporte_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Validar que dgReporte no sea null
            if (dgReporte == null) return;

            // Configurar columnas según el tipo de reporte
            var selectedItem = cmbTipoReporte?.SelectedItem as ComboBoxItem;
            string tipoReporte = selectedItem?.Content?.ToString() ?? "";

            dgReporte.Columns.Clear();

            if (tipoReporte.Contains("Ventas por Período"))
            {
                dgReporte.Columns.Add(new DataGridTextColumn { Header = "Fecha", Binding = new System.Windows.Data.Binding("Fecha"), Width = 120 });
                dgReporte.Columns.Add(new DataGridTextColumn { Header = "Hora", Binding = new System.Windows.Data.Binding("Hora"), Width = 80 });
                dgReporte.Columns.Add(new DataGridTextColumn { Header = "Método Pago", Binding = new System.Windows.Data.Binding("MetodoPago"), Width = 120 });
                dgReporte.Columns.Add(new DataGridTextColumn { Header = "Subtotal", Binding = new System.Windows.Data.Binding("SubtotalString"), Width = 100 });
                dgReporte.Columns.Add(new DataGridTextColumn { Header = "Descuento", Binding = new System.Windows.Data.Binding("DescuentoString"), Width = 100 });
                dgReporte.Columns.Add(new DataGridTextColumn { Header = "TOTAL", Binding = new System.Windows.Data.Binding("TotalString"), Width = 100, FontWeight = System.Windows.FontWeights.Bold });
            }
            else if (tipoReporte.Contains("Productos Más Vendidos"))
            {
                dgReporte.Columns.Add(new DataGridTextColumn { Header = "Producto", Binding = new System.Windows.Data.Binding("ProductoNombre"), Width = 250 });
                dgReporte.Columns.Add(new DataGridTextColumn { Header = "Cantidad Vendida", Binding = new System.Windows.Data.Binding("CantidadTotal"), Width = 120 });
                dgReporte.Columns.Add(new DataGridTextColumn { Header = "Precio Unitario", Binding = new System.Windows.Data.Binding("PrecioUnitarioString"), Width = 100 });
                dgReporte.Columns.Add(new DataGridTextColumn { Header = "Total Ventas", Binding = new System.Windows.Data.Binding("TotalVentasString"), Width = 120 });
                dgReporte.Columns.Add(new DataGridTextColumn { Header = "Ganancia", Binding = new System.Windows.Data.Binding("GananciaString"), Width = 120 });
            }
            else if (tipoReporte.Contains("Ganancias Reales"))
            {
                dgReporte.Columns.Add(new DataGridTextColumn { Header = "Fecha", Binding = new System.Windows.Data.Binding("Fecha"), Width = 100 });
                dgReporte.Columns.Add(new DataGridTextColumn { Header = "Ventas Totales", Binding = new System.Windows.Data.Binding("VentasString"), Width = 120 });
                dgReporte.Columns.Add(new DataGridTextColumn { Header = "Costos Totales", Binding = new System.Windows.Data.Binding("CostosString"), Width = 120 });
                dgReporte.Columns.Add(new DataGridTextColumn { Header = "Gastos del Día", Binding = new System.Windows.Data.Binding("GastosString"), Width = 120 });
                dgReporte.Columns.Add(new DataGridTextColumn { Header = "GANANCIA NETA", Binding = new System.Windows.Data.Binding("GananciaNetaString"), Width = 120, FontWeight = System.Windows.FontWeights.Bold });
            }
        }

        private void CmbPeriodo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = cmbPeriodo?.SelectedItem as ComboBoxItem;
            string periodo = selectedItem?.Content?.ToString() ?? "";

            if (periodo == "Personalizado")
            {
                if (pnlFechasPersonalizadas != null)
                    pnlFechasPersonalizadas.Visibility = Visibility.Visible;
            }
            else
            {
                if (pnlFechasPersonalizadas != null)
                    pnlFechasPersonalizadas.Visibility = Visibility.Collapsed;

                DateTime hoy = DateTime.Today;

                if (periodo == "Hoy")
                {
                    _fechaInicio = hoy;
                    _fechaFin = hoy;
                }
                else if (periodo == "Esta Semana")
                {
                    _fechaInicio = hoy.AddDays(-(int)hoy.DayOfWeek + (int)DayOfWeek.Monday);
                    _fechaFin = hoy;
                }
                else if (periodo == "Este Mes")
                {
                    _fechaInicio = new DateTime(hoy.Year, hoy.Month, 1);
                    _fechaFin = hoy;
                }

                if (dpFechaInicio != null) dpFechaInicio.SelectedDate = _fechaInicio;
                if (dpFechaFin != null) dpFechaFin.SelectedDate = _fechaFin;
            }
        }

        private void BtnGenerar_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = cmbTipoReporte?.SelectedItem as ComboBoxItem;
            string tipoReporte = selectedItem?.Content?.ToString() ?? "";

            // Obtener fechas
            if (cmbPeriodo.SelectedItem != null)
            {
                var periodoItem = cmbPeriodo.SelectedItem as ComboBoxItem;
                if (periodoItem?.Content?.ToString() == "Personalizado")
                {
                    if (dpFechaInicio.SelectedDate == null || dpFechaFin.SelectedDate == null)
                    {
                        MessageBox.Show("Seleccione fecha de inicio y fin.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    _fechaInicio = dpFechaInicio.SelectedDate.Value;
                    _fechaFin = dpFechaFin.SelectedDate.Value;
                }
            }

            if (tipoReporte.Contains("Ventas por Período"))
            {
                GenerarReporteVentas();
            }
            else if (tipoReporte.Contains("Productos Más Vendidos"))
            {
                GenerarReporteProductosMasVendidos();
            }
            else if (tipoReporte.Contains("Ganancias Reales"))
            {
                GenerarReporteGanancias();
            }
        }

        private void GenerarReporteVentas()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var ventas = db.Ventas
                        .Where(v => v.FechaHora >= _fechaInicio && v.FechaHora <= _fechaFin.AddDays(1).AddSeconds(-1))
                        .OrderBy(v => v.FechaHora)
                        .ToList();

                    _datosVentas = ventas.Select(v => new ReporteVentaDTO
                    {
                        Fecha = v.FechaHora.ToString("dd/MM/yyyy"),
                        Hora = v.FechaHora.ToString("HH:mm"),
                        MetodoPago = v.MetodoPago,
                        Subtotal = v.Subtotal,
                        SubtotalString = string.Format(new CultureInfo("es-CO"), "${0:N0}", v.Subtotal),
                        Descuento = v.Descuento,
                        DescuentoString = string.Format(new CultureInfo("es-CO"), "${0:N0}", v.Descuento),
                        Total = v.Total,
                        TotalString = string.Format(new CultureInfo("es-CO"), "${0:N0}", v.Total)
                    }).ToList();

                    if (dgReporte != null)
                        dgReporte.ItemsSource = _datosVentas;

                    // Calcular totales
                    decimal totalVentas = _datosVentas.Sum(v => v.Total);
                    int cantidadVentas = _datosVentas.Count;

                    // Calcular costos (aproximado basado en productos vendidos)
                    decimal totalCostos = 0;
                    foreach (var venta in ventas)
                    {
                        var detalles = db.DetalleVentas.Where(d => d.VentaId == venta.Id).ToList();
                        foreach (var detalle in detalles)
                        {
                            var producto = db.Productos.Find(detalle.ProductoId);
                            if (producto != null)
                            {
                                totalCostos += producto.Costo * detalle.Cantidad;
                            }
                        }
                    }

                    decimal gananciaNeta = totalVentas - totalCostos;

                    // Actualizar tarjetas
                    if (txtTotalVentas != null) txtTotalVentas.Text = string.Format(new CultureInfo("es-CO"), "${0:N0}", totalVentas);
                    if (txtCantidadVentas != null) txtCantidadVentas.Text = cantidadVentas.ToString();
                    if (txtTotalCostos != null) txtTotalCostos.Text = string.Format(new CultureInfo("es-CO"), "${0:N0}", totalCostos);
                    if (txtGananciaNeta != null) txtGananciaNeta.Text = string.Format(new CultureInfo("es-CO"), "${0:N0}", gananciaNeta);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar reporte: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GenerarReporteProductosMasVendidos()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var ventas = db.Ventas
                        .Where(v => v.FechaHora >= _fechaInicio && v.FechaHora <= _fechaFin.AddDays(1).AddSeconds(-1))
                        .ToList();

                    var ventaIds = ventas.Select(v => v.Id).ToList();

                    var detalles = db.DetalleVentas
                        .Where(d => ventaIds.Contains(d.VentaId))
                        .ToList();

                    var productosMasVendidos = detalles
                        .GroupBy(d => d.ProductoId)
                        .Select(g => new
                        {
                            ProductoId = g.Key,
                            CantidadTotal = g.Sum(d => d.Cantidad),
                            TotalVentas = g.Sum(d => d.Subtotal)
                        })
                        .OrderByDescending(x => x.CantidadTotal)
                        .Take(50) // Top 50 productos
                        .ToList();

                    _datosProductos = new System.Collections.Generic.List<ProductoMasVendidoDTO>();

                    foreach (var item in productosMasVendidos)
                    {
                        var producto = db.Productos.Find(item.ProductoId);
                        if (producto != null)
                        {
                            decimal ganancia = (producto.PrecioVenta - producto.Costo) * item.CantidadTotal;

                            _datosProductos.Add(new ProductoMasVendidoDTO
                            {
                                ProductoNombre = $"{producto.Nombre} ({producto.Referencia})",
                                CantidadTotal = item.CantidadTotal,
                                PrecioUnitario = producto.PrecioVenta,
                                PrecioUnitarioString = string.Format(new CultureInfo("es-CO"), "${0:N0}", producto.PrecioVenta),
                                TotalVentas = item.TotalVentas,
                                TotalVentasString = string.Format(new CultureInfo("es-CO"), "${0:N0}", item.TotalVentas),
                                Ganancia = ganancia,
                                GananciaString = string.Format(new CultureInfo("es-CO"), "${0:N0}", ganancia)
                            });
                        }
                    }

                    if (dgReporte != null)
                        dgReporte.ItemsSource = _datosProductos;

                    // Calcular totales
                    decimal totalVentas = _datosProductos.Sum(p => p.TotalVentas);
                    decimal totalGanancia = _datosProductos.Sum(p => p.Ganancia);

                    if (txtTotalVentas != null) txtTotalVentas.Text = string.Format(new CultureInfo("es-CO"), "${0:N0}", totalVentas);
                    if (txtCantidadVentas != null) txtCantidadVentas.Text = _datosProductos.Count.ToString();
                    if (txtTotalCostos != null) txtTotalCostos.Text = string.Format(new CultureInfo("es-CO"), "${0:N0}", (totalVentas - totalGanancia));
                    if (txtGananciaNeta != null) txtGananciaNeta.Text = string.Format(new CultureInfo("es-CO"), "${0:N0}", totalGanancia);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar reporte: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GenerarReporteGanancias()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var reporteDiario = new System.Collections.Generic.List<ReporteGananciaDiariaDTO>();

                    for (DateTime fecha = _fechaInicio; fecha <= _fechaFin; fecha = fecha.AddDays(1))
                    {
                        DateTime inicioDia = fecha;
                        DateTime finDia = fecha.AddDays(1).AddSeconds(-1);

                        var ventasDia = db.Ventas
                            .Where(v => v.FechaHora >= inicioDia && v.FechaHora <= finDia)
                            .ToList();

                        decimal ventasTotales = ventasDia.Sum(v => v.Total);
                        decimal costosTotales = 0;

                        foreach (var venta in ventasDia)
                        {
                            var detalles = db.DetalleVentas.Where(d => d.VentaId == venta.Id).ToList();
                            foreach (var detalle in detalles)
                            {
                                var producto = db.Productos.Find(detalle.ProductoId);
                                if (producto != null)
                                {
                                    costosTotales += producto.Costo * detalle.Cantidad;
                                }
                            }
                        }

                        // Obtener gastos del día
                        var caja = db.Cajas.FirstOrDefault(c => c.Fecha == fecha.ToString("yyyy-MM-dd"));
                        decimal gastosDia = caja?.TotalGastos ?? 0;

                        decimal gananciaNeta = ventasTotales - costosTotales - gastosDia;

                        reporteDiario.Add(new ReporteGananciaDiariaDTO
                        {
                            Fecha = fecha.ToString("dd/MM/yyyy"),
                            Ventas = ventasTotales,
                            VentasString = string.Format(new CultureInfo("es-CO"), "${0:N0}", ventasTotales),
                            Costos = costosTotales,
                            CostosString = string.Format(new CultureInfo("es-CO"), "${0:N0}", costosTotales),
                            Gastos = gastosDia,
                            GastosString = string.Format(new CultureInfo("es-CO"), "${0:N0}", gastosDia),
                            GananciaNeta = gananciaNeta,
                            GananciaNetaString = string.Format(new CultureInfo("es-CO"), "${0:N0}", gananciaNeta)
                        });
                    }

                    if (dgReporte != null)
                        dgReporte.ItemsSource = reporteDiario;

                    // Calcular totales
                    decimal totalVentas = reporteDiario.Sum(r => r.Ventas);
                    decimal totalCostos = reporteDiario.Sum(r => r.Costos);
                    decimal totalGastos = reporteDiario.Sum(r => r.Gastos);
                    decimal totalGanancia = reporteDiario.Sum(r => r.GananciaNeta);

                    if (txtTotalVentas != null) txtTotalVentas.Text = string.Format(new CultureInfo("es-CO"), "${0:N0}", totalVentas);
                    if (txtCantidadVentas != null) txtCantidadVentas.Text = reporteDiario.Count.ToString() + " días";
                    if (txtTotalCostos != null) txtTotalCostos.Text = string.Format(new CultureInfo("es-CO"), "${0:N0}", (totalCostos + totalGastos));
                    if (txtGananciaNeta != null) txtGananciaNeta.Text = string.Format(new CultureInfo("es-CO"), "${0:N0}", totalGanancia);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar reporte: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnExportarExcel_Click(object sender, RoutedEventArgs e)
        {
            if (dgReporte == null || dgReporte.ItemsSource == null || dgReporte.Items.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var saveDialog = new SaveFileDialog
            {
                Filter = "Excel File|*.xlsx",
                Title = "Guardar Reporte en Excel",
                FileName = $"Reporte_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
            };

            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    var workbook = new XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("Reporte");

                    // Agregar encabezados
                    int col = 1;
                    foreach (DataGridColumn column in dgReporte.Columns)
                    {
                        worksheet.Cell(1, col).Value = column.Header.ToString();
                        worksheet.Cell(1, col).Style.Font.Bold = true;
                        worksheet.Cell(1, col).Style.Fill.BackgroundColor = XLColor.FromColor(System.Drawing.Color.FromArgb(111, 66, 193));
                        worksheet.Cell(1, col).Style.Font.FontColor = XLColor.White;
                        col++;
                    }

                    // Agregar datos
                    int row = 2;
                    foreach (var item in dgReporte.Items)
                    {
                        col = 1;
                        foreach (DataGridColumn column in dgReporte.Columns)
                        {
                            if (column is DataGridTextColumn textColumn)
                            {
                                var binding = textColumn.Binding as System.Windows.Data.Binding;
                                if (binding != null)
                                {
                                    string propertyName = binding.Path.Path;
                                    var property = item.GetType().GetProperty(propertyName);
                                    if (property != null)
                                    {
                                        worksheet.Cell(row, col).Value = property.GetValue(item)?.ToString() ?? "";
                                    }
                                }
                            }
                            col++;
                        }
                        row++;
                    }

                    // Ajustar columnas
                    worksheet.Columns().AdjustToContents();

                    workbook.SaveAs(saveDialog.FileName);
                    MessageBox.Show("Reporte exportado correctamente a Excel.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al exportar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnExportarCSV_Click(object sender, RoutedEventArgs e)
        {
            if (dgReporte == null || dgReporte.ItemsSource == null || dgReporte.Items.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var saveDialog = new SaveFileDialog
            {
                Filter = "CSV File|*.csv",
                Title = "Guardar Reporte en CSV",
                FileName = $"Reporte_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    var csv = new System.Text.StringBuilder();

                    // Encabezados
                    var headers = dgReporte.Columns.Select(c => c.Header.ToString()).ToArray();
                    csv.AppendLine(string.Join(";", headers));

                    // Datos
                    foreach (var item in dgReporte.Items)
                    {
                        var values = new System.Collections.Generic.List<string>();
                        foreach (DataGridColumn column in dgReporte.Columns)
                        {
                            if (column is DataGridTextColumn textColumn)
                            {
                                var binding = textColumn.Binding as System.Windows.Data.Binding;
                                if (binding != null)
                                {
                                    string propertyName = binding.Path.Path;
                                    var property = item.GetType().GetProperty(propertyName);
                                    if (property != null)
                                    {
                                        values.Add(property.GetValue(item)?.ToString() ?? "");
                                    }
                                }
                            }
                        }
                        csv.AppendLine(string.Join(";", values));
                    }

                    System.IO.File.WriteAllText(saveDialog.FileName, csv.ToString(), System.Text.Encoding.UTF8);
                    MessageBox.Show("Reporte exportado correctamente a CSV.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al exportar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnImprimir_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Función de impresión en desarrollo.\nUse 'Exportar a Excel' e imprima desde Excel.",
                "Información", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnVolver_Click(object sender, RoutedEventArgs e)
        {
            MainWindow menu = new MainWindow();
            menu.Show();
            this.Close();
        }
    }

    // Clases DTO para los reportes
    public class ReporteVentaDTO
    {
        public string Fecha { get; set; } = "";
        public string Hora { get; set; } = "";
        public string MetodoPago { get; set; } = "";
        public decimal Subtotal { get; set; }
        public string SubtotalString { get; set; } = "";
        public decimal Descuento { get; set; }
        public string DescuentoString { get; set; } = "";
        public decimal Total { get; set; }
        public string TotalString { get; set; } = "";
    }

    public class ProductoMasVendidoDTO
    {
        public string ProductoNombre { get; set; } = "";
        public int CantidadTotal { get; set; }
        public decimal PrecioUnitario { get; set; }
        public string PrecioUnitarioString { get; set; } = "";
        public decimal TotalVentas { get; set; }
        public string TotalVentasString { get; set; } = "";
        public decimal Ganancia { get; set; }
        public string GananciaString { get; set; } = "";
    }

    public class ReporteGananciaDiariaDTO
    {
        public string Fecha { get; set; } = "";
        public decimal Ventas { get; set; }
        public string VentasString { get; set; } = "";
        public decimal Costos { get; set; }
        public string CostosString { get; set; } = "";
        public decimal Gastos { get; set; }
        public string GastosString { get; set; } = "";
        public decimal GananciaNeta { get; set; }
        public string GananciaNetaString { get; set; } = "";
    }
}