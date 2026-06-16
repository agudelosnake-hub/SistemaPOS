using SistemaPOS.Datos;
using SistemaPOS.Modelos;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace SistemaPOS
{
    public partial class InventarioWindow : Window
    {
        // Lista original que guarda todos los productos (para filtrar sin perder datos)
        private System.Collections.Generic.List<ProductoUnificado> _productosOriginales;

        public InventarioWindow()
        {
            InitializeComponent();
            CargarProductosUnificados();
        }

        private void CargarProductosUnificados()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var productosUnificados = new System.Collections.Generic.List<ProductoUnificado>();

                    // Cargar SOLO accesorios reales (excluir los que son espejos de celulares)
                    // Los espejos tienen referencia que empieza con "CEL-"
                    var accesorios = db.Productos
                        .Where(p => p.Estado == "ACTIVO" && !p.Referencia.StartsWith("CEL-"))
                        .ToList();

                    foreach (var acc in accesorios)
                    {
                        productosUnificados.Add(new ProductoUnificado
                        {
                            Id = acc.Id,
                            Tipo = "Accesorio",
                            Nombre = acc.Nombre,
                            Detalle = acc.Marca ?? "",
                            Referencia = acc.Referencia,
                            Costo = acc.Costo,
                            PrecioVenta = acc.PrecioVenta,
                            Stock = acc.Stock,
                            Estado = acc.Estado,
                            EsCelular = false
                        });
                    }

                    // Cargar celulares (de la tabla celulares)
                    var celulares = db.Celulares.Where(c => c.Estado == "ACTIVO").ToList();
                    foreach (var cel in celulares)
                    {
                        productosUnificados.Add(new ProductoUnificado
                        {
                            Id = cel.Id,
                            Tipo = "Celular",
                            Nombre = $"{cel.Marca} {cel.Modelo}",
                            Detalle = cel.Almacenamiento,
                            Referencia = cel.Imei1 ?? "",
                            Costo = cel.Costo,
                            PrecioVenta = cel.PrecioVenta,
                            Stock = cel.Stock,
                            Estado = cel.Estado,
                            EsCelular = true
                        });
                    }

                    // Guardar la lista original para poder filtrar sin perder datos
                    _productosOriginales = productosUnificados;

                    // Aplicar el filtro actual (por defecto "Todos")
                    AplicarFiltro();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar productos: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AplicarFiltro()
        {
            if (_productosOriginales == null) return;
            if (cmbFiltroTipo == null) return;

            var selectedItem = cmbFiltroTipo.SelectedItem as ComboBoxItem;
            if (selectedItem == null) return;

            string filtro = selectedItem.Content?.ToString() ?? "Todos";

            System.Collections.Generic.List<ProductoUnificado> productosFiltrados;

            if (filtro == "Todos")
            {
                productosFiltrados = _productosOriginales;
            }
            else if (filtro == "Accesorios")
            {
                productosFiltrados = _productosOriginales.Where(p => p.Tipo == "Accesorio").ToList();
            }
            else if (filtro == "Celulares")
            {
                productosFiltrados = _productosOriginales.Where(p => p.Tipo == "Celular").ToList();
            }
            else
            {
                productosFiltrados = _productosOriginales;
            }

            dgProductos.ItemsSource = productosFiltrados;
            txtTotalProductos.Text = productosFiltrados.Count.ToString();
        }

        private void CmbFiltroTipo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Aplicar filtro cuando cambie la selección
            AplicarFiltro();
        }

        private void BtnNuevoAccesorio_Click(object sender, RoutedEventArgs e)
        {
            ProductoWindow productoWindow = new ProductoWindow();
            productoWindow.ShowDialog();
            CargarProductosUnificados();
        }

        private void BtnNuevoCelular_Click(object sender, RoutedEventArgs e)
        {
            CelularWindow celularWindow = new CelularWindow();
            celularWindow.ShowDialog();
            CargarProductosUnificados();
        }

        private void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            if (dgProductos.SelectedItem == null)
            {
                MessageBox.Show("Por favor seleccione un producto para editar.",
                    "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var producto = (ProductoUnificado)dgProductos.SelectedItem;

            if (producto.EsCelular)
            {
                // Abrir formulario de celular
                using (var db = new AppDbContext())
                {
                    var celular = db.Celulares.Find(producto.Id);
                    if (celular != null)
                    {
                        CelularWindow celularWindow = new CelularWindow(celular);
                        celularWindow.ShowDialog();
                        CargarProductosUnificados();
                    }
                }
            }
            else
            {
                // Abrir formulario de accesorio
                using (var db = new AppDbContext())
                {
                    var accesorio = db.Productos.Find(producto.Id);
                    if (accesorio != null)
                    {
                        ProductoWindow productoWindow = new ProductoWindow(accesorio);
                        productoWindow.ShowDialog();
                        CargarProductosUnificados();
                    }
                }
            }
        }

        private void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            if (dgProductos.SelectedItem == null)
            {
                MessageBox.Show("Por favor seleccione un producto para eliminar.",
                    "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var producto = (ProductoUnificado)dgProductos.SelectedItem;
            var resultado = MessageBox.Show(
                $"¿Está seguro que desea eliminar '{producto.Nombre}'?",
                "Confirmar Eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Yes)
            {
                try
                {
                    using (var db = new AppDbContext())
                    {
                        if (producto.EsCelular)
                        {
                            // Eliminar celular Y su producto espejo
                            var celular = db.Celulares.Find(producto.Id);
                            if (celular != null)
                            {
                                // Buscar y eliminar el producto espejo
                                string imei = celular.Imei1 ?? "";
                                var productoEspejo = db.Productos.FirstOrDefault(p => p.CodigoBarras == $"CELULAR-{imei}");
                                if (productoEspejo != null)
                                {
                                    db.Productos.Remove(productoEspejo);
                                }
                                db.Celulares.Remove(celular);
                            }
                        }
                        else
                        {
                            var accesorio = db.Productos.Find(producto.Id);
                            if (accesorio != null)
                            {
                                db.Productos.Remove(accesorio);
                            }
                        }
                        db.SaveChanges();
                        MessageBox.Show("Producto eliminado correctamente.",
                            "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                        CargarProductosUnificados();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar: {ex.Message}",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DgProductos_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            BtnEditar_Click(sender, e);
        }

        private void BtnVolver_Click(object sender, RoutedEventArgs e)
        {
            MainWindow menuPrincipal = new MainWindow();
            menuPrincipal.Show();
            this.Close();
        }
    }
}