using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using ProyectoDistribuidora2025.Models;
using ProyectoDistribuidora2025.Services;
using System.Diagnostics;
using System.IO;
using System.Windows.Media.Imaging;
using ProyectoDistribuidora2025.Views;

namespace ProyectoDistribuidora2025.Views
{
    public partial class ProductosWindow : Window
    {
        private readonly ProductoService _productoService = new ProductoService();
        private ObservableCollection<Producto> _productos;
        private ObservableCollection<Categoria> _categorias;
        private bool _esNuevo = false;
        private string? _localImagePath;
        private string? _processedImagePath;

        public ProductosWindow()
        {
            InitializeComponent();
            CargarDatosAsync();
        }


        private void UpdateImagePreview()
        {
            // limpia la preview si no hay URL válida
            if (Uri.TryCreate(txtUrlImagen.Text, UriKind.Absolute, out var uri))
            {
                imgPreview.Source = new BitmapImage(uri);
            }
            else
            {
                imgPreview.Source = null;
            }
        }
        private async void CargarDatosAsync()
        {
            // Carga categorías para el ComboBox
            _categorias = new ObservableCollection<Categoria>(await _productoService.GetAllCategoriasAsync());
            cbCategoria.ItemsSource = _categorias;

            // Carga productos para el DataGrid
            _productos = await _productoService.GetAllProductosAsync();
            dgProductos.ItemsSource = _productos;

            LimpiarFormulario();
            HabilitarFormulario(false);
        }

        private void HabilitarFormulario(bool habilitado)
        {
            txtIdProd.IsEnabled = habilitado;
            txtNombre.IsEnabled = habilitado;
            chkEstado.IsEnabled = habilitado;
            cbCategoria.IsEnabled = habilitado;
            txtStock.IsEnabled = habilitado;
            txtDescripcion.IsEnabled = habilitado;
            txtPrecioUnitario.IsEnabled = habilitado;
            txtPrecioMayor.IsEnabled = habilitado;
            txtMarca.IsEnabled = habilitado;
            txtCodBarras.IsEnabled = habilitado;
            btnGuardar.IsEnabled = habilitado;
        }

        private void LimpiarFormulario()
        {
            txtIdProd.Clear();
            txtNombre.Clear();
            chkEstado.IsChecked = true;
            cbCategoria.SelectedIndex = -1;
            txtStock.Clear();
            txtDescripcion.Clear();
            txtPrecioUnitario.Clear();
            txtPrecioMayor.Clear();
            txtMarca.Clear();
            txtCodBarras.Clear();
        }

        private void BtnNuevo_Click(object sender, RoutedEventArgs e)
        {
            _esNuevo = true;
            LimpiarFormulario();
            HabilitarFormulario(true);
        }

        private async void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            // 1) Validaciones básicas
            if (string.IsNullOrWhiteSpace(txtIdProd.Text))
            {
                MessageBox.Show("Debe ingresar un ID de producto.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debe ingresar un nombre.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2) Parsear numéricos con TryParse
            if (!int.TryParse(txtStock.Text, out int stock))
            {
                MessageBox.Show("El Stock debe ser un número entero válido.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!decimal.TryParse(txtPrecioUnitario.Text, out decimal precioUni))
            {
                MessageBox.Show("El Precio Unitario debe ser un número decimal válido.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!decimal.TryParse(txtPrecioMayor.Text, out decimal precioMay))
            {
                MessageBox.Show("El Precio al Mayor debe ser un número decimal válido.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            // El código de barras podría ser opcional: si falla, lo dejamos en 0
            long codBarras = 0;
            if (!string.IsNullOrWhiteSpace(txtCodBarras.Text) &&
                !long.TryParse(txtCodBarras.Text, out codBarras))
            {
                MessageBox.Show("El Código de Barras debe ser un número entero válido.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 3) Crear el objeto
            var producto = new Producto
            {
                IdProd = txtIdProd.Text.Trim(),
                NomProducto = txtNombre.Text.Trim(),
                Estado = chkEstado.IsChecked == true,
                IdCategoria = (int)(cbCategoria.SelectedValue ?? 0),
                Stock = stock,
                Descripcion = txtDescripcion.Text.Trim(),
                PrecioUnitario = precioUni,
                PrecioMayor = precioMay,
                Marca = txtMarca.Text.Trim(),
                CodBarras = codBarras
            };

            if (!string.IsNullOrEmpty(txtUrlImagen.Text))
            {
                producto.Imagen = txtUrlImagen.Text;
            }
            else if (!string.IsNullOrEmpty(_processedImagePath))
            {
                // flujo antiguo: sube el archivo procesado
                var client = await SupabaseService.Instance.GetClientAsync();
                var storage = client.Storage;
                var key = $"productos/{producto.IdProd}/{Path.GetFileName(_processedImagePath)}";
                await storage
                      .From("imgproductos")
                      .Upload(key, _processedImagePath);
                producto.Imagen = storage
                                  .From("imgproductos")
                                  .GetPublicUrl(key);
            }

            // 4) Llamar al servicio
            bool ok = _esNuevo
                ? await _productoService.CreateProductoAsync(producto)
                : await _productoService.UpdateProductoAsync(producto);

            if (ok)
            {
                MessageBox.Show("Operación exitosa", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                CargarDatosAsync();
            }
            else
            {
                MessageBox.Show("Ocurrió un error al guardar", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            if (dgProductos.SelectedItem is Producto p)
            {
                var resp = MessageBox.Show($"¿Eliminar \"{p.NomProducto}\"?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (resp == MessageBoxResult.Yes)
                {
                    await _productoService.DeleteProductoAsync(p.IdProd);
                    MessageBox.Show("Producto eliminado", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    CargarDatosAsync();
                }
            }
        }

        private async void BtnSeleccionarImagen_Click(object sender, RoutedEventArgs e)
        {
            var win = new ImagenWindow();
            if (win.ShowDialog() == true && !string.IsNullOrEmpty(win.PublicUrl))
            {
                txtUrlImagen.Text = win.PublicUrl;
                UpdateImagePreview();
            }
        }


        private void DgProductos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgProductos.SelectedItem is Producto p)
            {
                _esNuevo = false;
                txtIdProd.Text = p.IdProd;
                txtNombre.Text = p.NomProducto;
                chkEstado.IsChecked = p.Estado;
                cbCategoria.SelectedValue = p.IdCategoria;
                txtStock.Text = p.Stock.ToString();
                txtDescripcion.Text = p.Descripcion;
                txtPrecioUnitario.Text = p.PrecioUnitario?.ToString();
                txtPrecioMayor.Text = p.PrecioMayor?.ToString();
                txtMarca.Text = p.Marca;
                txtCodBarras.Text = p.CodBarras?.ToString();
                txtUrlImagen.Text = p.Imagen;
                UpdateImagePreview();
                HabilitarFormulario(true);
            }
            else
            {
                HabilitarFormulario(false);
                imgPreview.Source = null;

            }
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            // cierra la ventana
            this.Close();
        }

        private void TxtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            // filtro simple por nombre
            var texto = txtBuscar.Text.Trim().ToLower();
            var listaFiltrada = _productos
                .Where(p => p.NomProducto.ToLower().Contains(texto))
                .ToList();
            dgProductos.ItemsSource = listaFiltrada;
            lblInfo.Text = $"Total de productos: {listaFiltrada.Count}";
        }

        private void BtnRefrescar_Click(object sender, RoutedEventArgs e)
        {
            // recarga de la base de datos
            CargarDatosAsync();
        }

        private void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            if (dgProductos.SelectedItem is Producto p)
            {
                _esNuevo = false;
                // rellena formulario igual que en SelectionChanged
                txtIdProd.Text = p.IdProd;
                txtNombre.Text = p.NomProducto;
                chkEstado.IsChecked = p.Estado;
                cbCategoria.SelectedValue = p.IdCategoria;
                txtStock.Text = p.Stock.ToString();
                txtDescripcion.Text = p.Descripcion;
                txtPrecioUnitario.Text = p.PrecioUnitario?.ToString();
                txtPrecioMayor.Text = p.PrecioMayor?.ToString();
                txtMarca.Text = p.Marca;
                txtCodBarras.Text = p.CodBarras?.ToString();
                txtUrlImagen.Text = p.Imagen;
                UpdateImagePreview();

                HabilitarFormulario(true);
                btnGuardar.IsEnabled = true;
                btnCancelar.IsEnabled = true;
            }
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            // limpia y desactiva edición
            LimpiarFormulario();
            HabilitarFormulario(false);
            btnCancelar.IsEnabled = false;
            btnGuardar.IsEnabled = false;
        }
    }
}
