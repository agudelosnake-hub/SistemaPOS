using SistemaPOS.Datos;
using SistemaPOS.Modelos;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SistemaPOS
{
    public partial class VentasWindow : Window
    {
        private ObservableCollection<DetalleVentaItem>? _carrito;
        private int _usuarioIdActual = 1;

        public VentasWindow()
        {
            InitializeComponent();
            _carrito = new ObservableCollection<DetalleVentaItem>();

            if (dgCarrito != null)
            {
                dgCarrito.ItemsSource = _carrito;
            }

            CargarProductos();
        }

        private void CargarProductos()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var productos = db.Productos
                        .Where(p => p.Estado == "ACTIVO" && p.Stock > 0)
                        .ToList();

                    if (dgProductos != null)
                    {
                        dgProductos.ItemsSource = productos;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar productos: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            string texto = txtBusqueda?.Text.Trim().ToLower() ?? "";

            if (string.IsNullOrEmpty(texto))
            {
                CargarProductos();
                return;
            }

            try
            {
                using (var db = new AppDbContext())
                {
                    var productos = db.Productos
                        .Where(p => p.Estado == "ACTIVO" && p.Stock > 0 &&
                                   (p.Nombre.ToLower().Contains(texto) ||
                                    p.Referencia.ToLower().Contains(texto) ||
                                    (p.CodigoBarras != null && p.CodigoBarras.ToLower().Contains(texto))))
                        .ToList();

                    if (dgProductos != null)
                    {
                        dgProductos.ItemsSource = productos;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TxtBusqueda_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Búsqueda en tiempo real opcional
        }

        private void TxtBusqueda_GotFocus(object sender, RoutedEventArgs e)
        {
            txtBusqueda?.SelectAll();
        }

        private void TxtBusqueda_LostFocus(object sender, RoutedEventArgs e)
        {
            // No hacer nada
        }

        private void DgProductos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // No hacer nada
        }

        private void TxtBusqueda_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                BtnBuscar_Click(sender, e);
            }
        }

        private void DgProductos_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgProductos?.SelectedItem == null) return;

            var producto = (Modelos.Producto)dgProductos.SelectedItem;
            AgregarAlCarrito(producto);
        }

        private void AgregarAlCarrito(Modelos.Producto producto)
        {
            if (_carrito == null)
            {
                _carrito = new ObservableCollection<DetalleVentaItem>();
            }

            var itemExistente = _carrito.FirstOrDefault(i => i.ProductoId == producto.Id);

            if (itemExistente != null)
            {
                if (itemExistente.Cantidad >= producto.Stock)
                {
                    MessageBox.Show($"No hay suficiente stock de '{producto.Nombre}'.\nStock disponible: {producto.Stock}",
                        "Stock insuficiente", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                itemExistente.Cantidad++;
                itemExistente.Subtotal = itemExistente.Cantidad * itemExistente.PrecioUnitario;
            }
            else
            {
                if (producto.Stock <= 0)
                {
                    MessageBox.Show($"El producto '{producto.Nombre}' no tiene stock disponible.",
                        "Sin stock", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _carrito.Add(new DetalleVentaItem
                {
                    ProductoId = producto.Id,
                    ProductoNombre = producto.Nombre,
                    PrecioUnitario = producto.PrecioVenta,
                    Cantidad = 1,
                    Subtotal = producto.PrecioVenta
                });
            }

            if (dgCarrito != null)
            {
                dgCarrito.Items.Refresh();
            }

            CalcularTotales();
        }

        private void CalcularTotales()
        {
            if (_carrito == null)
            {
                _carrito = new ObservableCollection<DetalleVentaItem>();
            }

            decimal subtotal = _carrito.Any() ? _carrito.Sum(i => i.Subtotal) : 0;

            if (txtSubtotal != null)
            {
                txtSubtotal.Text = string.Format(new CultureInfo("es-CO"), "${0:N0}", subtotal);
            }

            decimal descuento = 0;
            if (txtDescuento != null && decimal.TryParse(txtDescuento.Text, NumberStyles.Any, new CultureInfo("es-CO"), out descuento))
            {
                if (descuento > subtotal)
                {
                    descuento = subtotal;
                    if (txtDescuento != null)
                    {
                        txtDescuento.Text = descuento.ToString("N0", new CultureInfo("es-CO"));
                    }
                }
            }
            else
            {
                descuento = 0;
            }

            decimal total = subtotal - descuento;

            if (txtTotal != null)
            {
                txtTotal.Text = string.Format(new CultureInfo("es-CO"), "${0:N0}", total);
            }
        }

        private void TxtDescuento_TextChanged(object sender, TextChangedEventArgs e)
        {
            CalcularTotales();
        }

        private void BtnEliminarItem_Click(object sender, RoutedEventArgs e)
        {
            if (dgCarrito?.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un producto del carrito para eliminar.",
                    "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var item = (DetalleVentaItem)dgCarrito.SelectedItem;
            _carrito?.Remove(item);

            if (dgCarrito != null)
            {
                dgCarrito.Items.Refresh();
            }

            CalcularTotales();
        }

        private void BtnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            var resultado = MessageBox.Show("¿Está seguro que desea limpiar el carrito?",
                "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Yes)
            {
                _carrito?.Clear();

                if (dgCarrito != null)
                {
                    dgCarrito.Items.Refresh();
                }

                if (txtDescuento != null)
                {
                    txtDescuento.Text = "0";
                }

                CalcularTotales();
            }
        }

        private void BtnVender_Click(object sender, RoutedEventArgs e)
        {
            if (_carrito == null || _carrito.Count == 0)
            {
                MessageBox.Show("El carrito está vacío. Agregue productos antes de vender.",
                    "Carrito vacío", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedItem = cmbMetodoPago?.SelectedItem as ComboBoxItem;
            string metodoPago = selectedItem?.Content?.ToString() ?? "Efectivo";

            decimal subtotal = _carrito.Sum(i => i.Subtotal);
            decimal descuento = 0;
            decimal.TryParse(txtDescuento?.Text ?? "0", NumberStyles.Any, new CultureInfo("es-CO"), out descuento);
            decimal total = subtotal - descuento;

            var resultado = MessageBox.Show(
                $"¿Confirmar venta?\n\n" +
                $"Productos: {_carrito.Count}\n" +
                $"Subtotal: ${subtotal:N0}\n" +
                $"Descuento: ${descuento:N0}\n" +
                $"TOTAL: ${total:N0}\n" +
                $"Método de pago: {metodoPago}",
                "Confirmar Venta", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Yes)
            {
                try
                {
                    using (var db = new AppDbContext())
                    {
                        var venta = new Modelos.Venta
                        {
                            FechaHora = DateTime.Now,
                            UsuarioId = _usuarioIdActual,
                            Subtotal = subtotal,
                            Descuento = descuento,
                            Total = total,
                            MetodoPago = metodoPago,
                            Estado = "COMPLETADA",
                            IngresadoACaja = false
                        };
                        db.Ventas.Add(venta);
                        db.SaveChanges();

                        foreach (var item in _carrito)
                        {
                            var detalle = new Modelos.DetalleVenta
                            {
                                VentaId = venta.Id,
                                ProductoId = item.ProductoId,
                                Cantidad = item.Cantidad,
                                PrecioUnitario = item.PrecioUnitario,
                                Subtotal = item.Subtotal
                            };
                            db.DetalleVentas.Add(detalle);

                            var producto = db.Productos.Find(item.ProductoId);
                            if (producto != null)
                            {
                                producto.Stock -= item.Cantidad;
                                db.Productos.Update(producto);

                                // Si es un celular (referencia empieza con "CEL-"), actualizar stock en tabla celulares
                                if (producto.Referencia != null && producto.Referencia.StartsWith("CEL-"))
                                {
                                    string imei = producto.CodigoBarras?.Replace("CELULAR-", "") ?? "";
                                    var celular = db.Celulares.FirstOrDefault(c => c.Imei1 == imei);
                                    if (celular != null)
                                    {
                                        celular.Stock -= item.Cantidad;
                                        db.Celulares.Update(celular);
                                    }
                                }
                            }
                        }

                        db.SaveChanges();

                        MessageBox.Show(
                            $"✓ Venta registrada exitosamente.\n\n" +
                            $"Total: ${total:N0}\n" +
                            $"Método de pago: {metodoPago}",
                            "Venta Exitosa", MessageBoxButton.OK, MessageBoxImage.Information);

                        _carrito.Clear();

                        if (dgCarrito != null)
                        {
                            dgCarrito.Items.Refresh();
                        }

                        if (txtDescuento != null)
                        {
                            txtDescuento.Text = "0";
                        }

                        CalcularTotales();
                        CargarProductos();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al registrar la venta: {ex.Message}",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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

    public class DetalleVentaItem
    {
        public int ProductoId { get; set; }
        public string ProductoNombre { get; set; } = "";
        public decimal PrecioUnitario { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }
    }
}