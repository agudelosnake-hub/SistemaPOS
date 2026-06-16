using SistemaPOS.Datos;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SistemaPOS
{
    public partial class ProductoWindow : Window
    {
        private Modelos.Producto? _productoEditar;
        private bool _actualizandoTexto = false;

        public ProductoWindow()
        {
            InitializeComponent();
            _productoEditar = null;
        }

        public ProductoWindow(Modelos.Producto producto)
        {
            InitializeComponent();
            _productoEditar = producto;
            CargarDatosProducto(producto);
        }

        private void CargarDatosProducto(Modelos.Producto producto)
        {
            Title = "Editar Producto";
            txtReferencia.Text = producto.Referencia;
            txtNombre.Text = producto.Nombre;
            txtCodigoBarras.Text = producto.CodigoBarras;
            txtMarca.Text = producto.Marca;
            txtCosto.Text = FormatearNumero(producto.Costo);
            txtPrecioVenta.Text = FormatearNumero(producto.PrecioVenta);
            txtStock.Text = producto.Stock.ToString();
            txtStockMinimo.Text = producto.StockMinimo.ToString();
        }

        // Método para formatear números con separador de miles
        private string FormatearNumero(decimal valor)
        {
            if (valor == 0) return "";
            return valor.ToString("N0", new CultureInfo("es-CO"));
        }

        // Evento TextChanged para formatear automáticamente
        private void TxtPrecio_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_actualizandoTexto) return;

            var textBox = sender as TextBox;
            if (textBox == null) return;

            // Guardar posición del cursor
            int cursorPosition = textBox.SelectionStart;
            int longitudOriginal = textBox.Text.Length;

            // Limpiar el texto (quitar puntos)
            string textoLimpio = textBox.Text.Replace(".", "").Replace(",", "");

            if (string.IsNullOrEmpty(textoLimpio))
            {
                textBox.Text = "";
                return;
            }

            // Solo permitir números
            if (!Regex.IsMatch(textoLimpio, @"^\d+$"))
            {
                return;
            }

            // Formatear con separador de miles
            if (decimal.TryParse(textoLimpio, out decimal valor))
            {
                _actualizandoTexto = true;
                textBox.Text = FormatearNumero(valor);

                // Ajustar posición del cursor
                int nuevaLongitud = textBox.Text.Length;
                int diferencia = nuevaLongitud - longitudOriginal;
                textBox.SelectionStart = cursorPosition + diferencia;
                _actualizandoTexto = false;
            }
        }

        // Evento para permitir solo números
        private void TxtPrecio_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Solo permitir dígitos
            e.Handled = !Regex.IsMatch(e.Text, @"^\d+$");
        }

        // Evento para campos numéricos sin formato (stock)
        private void TxtNumero_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^\d+$");
        }

        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReferencia.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Los campos Referencia y Nombre son obligatorios.",
                    "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Parsear los valores formateados
                decimal costo = ParsearDecimal(txtCosto.Text);
                decimal precioVenta = ParsearDecimal(txtPrecioVenta.Text);
                int stock = string.IsNullOrWhiteSpace(txtStock.Text) ? 0 : int.Parse(txtStock.Text);
                int stockMinimo = string.IsNullOrWhiteSpace(txtStockMinimo.Text) ? 5 : int.Parse(txtStockMinimo.Text);

                using (var db = new AppDbContext())
                {
                    if (_productoEditar == null)
                    {
                        // Nuevo producto
                        var producto = new Modelos.Producto
                        {
                            Referencia = txtReferencia.Text.Trim(),
                            Nombre = txtNombre.Text.Trim(),
                            CodigoBarras = txtCodigoBarras.Text.Trim(),
                            Marca = txtMarca.Text.Trim(),
                            Costo = costo,
                            PrecioVenta = precioVenta,
                            Stock = stock,
                            StockMinimo = stockMinimo,
                            Estado = "ACTIVO"
                        };

                        db.Productos.Add(producto);
                        MessageBox.Show("Producto guardado correctamente.",
                            "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        // Editar producto
                        _productoEditar.Referencia = txtReferencia.Text.Trim();
                        _productoEditar.Nombre = txtNombre.Text.Trim();
                        _productoEditar.CodigoBarras = txtCodigoBarras.Text.Trim();
                        _productoEditar.Marca = txtMarca.Text.Trim();
                        _productoEditar.Costo = costo;
                        _productoEditar.PrecioVenta = precioVenta;
                        _productoEditar.Stock = stock;
                        _productoEditar.StockMinimo = stockMinimo;

                        db.Productos.Update(_productoEditar);
                        MessageBox.Show("Producto actualizado correctamente.",
                            "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    }

                    db.SaveChanges();
                    this.DialogResult = true;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Método para parsear texto formateado a decimal
        private decimal ParsearDecimal(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return 0;

            // Limpiar el texto (quitar puntos y comas)
            string textoLimpio = texto.Replace(".", "").Replace(",", "");

            if (decimal.TryParse(textoLimpio, out decimal valor))
                return valor;

            return 0;
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}