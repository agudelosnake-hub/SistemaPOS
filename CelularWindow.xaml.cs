using SistemaPOS.Datos;
using SistemaPOS.Modelos;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SistemaPOS
{
    public partial class CelularWindow : Window
    {
        private Modelos.Celular? _celularEditar;
        private bool _actualizandoTexto = false;

        public CelularWindow()
        {
            InitializeComponent();
            _celularEditar = null;
        }

        public CelularWindow(Modelos.Celular celular)
        {
            InitializeComponent();
            _celularEditar = celular;
            CargarDatosCelular(celular);
        }

        private void CargarDatosCelular(Modelos.Celular celular)
        {
            Title = "Editar Celular";
            txtMarca.Text = celular.Marca;
            txtModelo.Text = celular.Modelo;

            foreach (var item in cmbAlmacenamiento.Items)
            {
                if (((ComboBoxItem)item).Content.ToString() == celular.Almacenamiento)
                {
                    cmbAlmacenamiento.SelectedItem = item;
                    break;
                }
            }

            txtColor.Text = celular.Color;
            txtImei1.Text = celular.Imei1;
            txtImei2.Text = celular.Imei2;
            txtCosto.Text = FormatearNumero(celular.Costo);
            txtPrecioVenta.Text = FormatearNumero(celular.PrecioVenta);
            txtStock.Text = celular.Stock.ToString();
        }

        private string FormatearNumero(decimal valor)
        {
            if (valor == 0) return "";
            return valor.ToString("N0", new CultureInfo("es-CO"));
        }

        private void TxtPrecio_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_actualizandoTexto) return;

            var textBox = sender as TextBox;
            if (textBox == null) return;

            int cursorPosition = textBox.SelectionStart;
            int longitudOriginal = textBox.Text.Length;

            string textoLimpio = textBox.Text.Replace(".", "").Replace(",", "");

            if (string.IsNullOrEmpty(textoLimpio))
            {
                textBox.Text = "";
                return;
            }

            if (!Regex.IsMatch(textoLimpio, @"^\d+$"))
            {
                return;
            }

            if (decimal.TryParse(textoLimpio, out decimal valor))
            {
                _actualizandoTexto = true;
                textBox.Text = FormatearNumero(valor);

                int nuevaLongitud = textBox.Text.Length;
                int diferencia = nuevaLongitud - longitudOriginal;
                textBox.SelectionStart = cursorPosition + diferencia;
                _actualizandoTexto = false;
            }
        }

        private void TxtPrecio_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^\d+$");
        }

        private void TxtNumero_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^\d+$");
        }

        private string GenerarReferenciaCelular(string imei1, string marca, string modelo)
        {
            string identificador = !string.IsNullOrWhiteSpace(imei1) ? imei1 : $"{marca}-{modelo}";
            return $"CEL-{identificador}";
        }

        private string GenerarNombreCelular(string marca, string modelo, string almacenamiento)
        {
            return $"📱 {marca} {modelo} {almacenamiento}";
        }

        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMarca.Text) ||
                string.IsNullOrWhiteSpace(txtModelo.Text))
            {
                MessageBox.Show("Los campos Marca y Modelo son obligatorios.",
                    "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                decimal costo = ParsearDecimal(txtCosto.Text);
                decimal precioVenta = ParsearDecimal(txtPrecioVenta.Text);
                int stock = string.IsNullOrWhiteSpace(txtStock.Text) ? 0 : int.Parse(txtStock.Text);

                var comboBoxItem = cmbAlmacenamiento.SelectedItem as ComboBoxItem;
                string almacenamiento = comboBoxItem?.Content?.ToString() ?? "";

                string referencia = GenerarReferenciaCelular(txtImei1.Text.Trim(), txtMarca.Text.Trim(), txtModelo.Text.Trim());
                string nombreCelular = GenerarNombreCelular(txtMarca.Text.Trim(), txtModelo.Text.Trim(), almacenamiento);

                using (var db = new AppDbContext())
                {
                    if (_celularEditar == null)
                    {
                        // NUEVO CELULAR
                        var celular = new Modelos.Celular
                        {
                            Marca = txtMarca.Text.Trim(),
                            Modelo = txtModelo.Text.Trim(),
                            Almacenamiento = almacenamiento,
                            Color = txtColor.Text.Trim(),
                            Imei1 = txtImei1.Text.Trim(),
                            Imei2 = txtImei2.Text.Trim(),
                            Costo = costo,
                            PrecioVenta = precioVenta,
                            Stock = stock,
                            Estado = "ACTIVO",
                            FechaIngreso = DateTime.Now
                        };
                        db.Celulares.Add(celular);

                        // CREAR PRODUCTO ESPEJO en tabla productos para que aparezca en POS
                        // Usamos CategoriaId = 1 (primera categoría disponible) o creamos una nueva
                        var productoEspejo = new Modelos.Producto
                        {
                            CodigoBarras = $"CELULAR-{txtImei1.Text.Trim()}",
                            Referencia = referencia,
                            Nombre = nombreCelular,
                            Marca = txtMarca.Text.Trim(),
                            CategoriaId = 1, // Usamos la primera categoría (ajusta si necesitas)
                            Costo = costo,
                            PrecioVenta = precioVenta,
                            Stock = stock,
                            StockMinimo = 1,
                            Estado = "ACTIVO"
                        };
                        db.Productos.Add(productoEspejo);

                        db.SaveChanges();
                        MessageBox.Show($"Celular guardado correctamente.\nReferencia: {referencia}\nYa está disponible en Ventas POS.",
                            "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        // EDITAR CELULAR
                        _celularEditar.Marca = txtMarca.Text.Trim();
                        _celularEditar.Modelo = txtModelo.Text.Trim();
                        _celularEditar.Almacenamiento = almacenamiento;
                        _celularEditar.Color = txtColor.Text.Trim();
                        _celularEditar.Imei1 = txtImei1.Text.Trim();
                        _celularEditar.Imei2 = txtImei2.Text.Trim();
                        _celularEditar.Costo = costo;
                        _celularEditar.PrecioVenta = precioVenta;
                        _celularEditar.Stock = stock;

                        // ACTUALIZAR PRODUCTO ESPEJO
                        string referenciaActualizada = GenerarReferenciaCelular(txtImei1.Text.Trim(), txtMarca.Text.Trim(), txtModelo.Text.Trim());
                        var productoEspejo = db.Productos.FirstOrDefault(p => p.Referencia == referenciaActualizada);

                        if (productoEspejo != null)
                        {
                            productoEspejo.Nombre = nombreCelular;
                            productoEspejo.Marca = txtMarca.Text.Trim();
                            productoEspejo.Costo = costo;
                            productoEspejo.PrecioVenta = precioVenta;
                            productoEspejo.Stock = stock;
                            productoEspejo.CodigoBarras = $"CELULAR-{txtImei1.Text.Trim()}";
                            db.Productos.Update(productoEspejo);
                        }
                        else
                        {
                            // Si no existe, lo creamos
                            productoEspejo = new Modelos.Producto
                            {
                                CodigoBarras = $"CELULAR-{txtImei1.Text.Trim()}",
                                Referencia = referenciaActualizada,
                                Nombre = nombreCelular,
                                Marca = txtMarca.Text.Trim(),
                                CategoriaId = 1,
                                Costo = costo,
                                PrecioVenta = precioVenta,
                                Stock = stock,
                                StockMinimo = 1,
                                Estado = "ACTIVO"
                            };
                            db.Productos.Add(productoEspejo);
                        }

                        db.Celulares.Update(_celularEditar);
                        db.SaveChanges();
                        MessageBox.Show("Celular actualizado correctamente.",
                            "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    }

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

        private decimal ParsearDecimal(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return 0;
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