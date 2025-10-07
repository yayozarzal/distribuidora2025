using Microsoft.Win32;
using ProyectoDistribuidora2025.Services;
using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Media;

namespace ProyectoDistribuidora2025.Views
{
    public partial class ImagenWindow : Window
    {
        private string? _origPath;
        private string? _procPath;
        public string? PublicUrl { get; private set; }

        public ImagenWindow()
        {
            InitializeComponent();
            ActualizarEstadoInterfaz();
        }

        private void BtnSeleccionar_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Todos los archivos|*.*",
                Title = "Seleccionar imagen del producto"
            };

            if (dlg.ShowDialog() != true) return;

            try
            {
                _origPath = dlg.FileName;

                // Cargar y mostrar la imagen
                var bitmap = new BitmapImage(new Uri(_origPath));
                imgPreview.Source = bitmap;

                // Ocultar placeholder y mostrar información del archivo
                placeholderPanel.Visibility = Visibility.Collapsed;
                lblArchivo.Text = $"📄 {Path.GetFileName(_origPath)}";
                lblArchivo.Foreground = new SolidColorBrush(Color.FromRgb(0x28, 0xa7, 0x45)); // Verde

                // Habilitar botón de aplicar filtros
                btnAplicar.IsEnabled = true;

                ActualizarEstado("Imagen cargada correctamente. Puedes aplicar filtros si lo deseas.", Colors.Green);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar la imagen:\n{ex.Message}",
                               "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                ActualizarEstado("Error al cargar la imagen.", Colors.Red);
            }
        }

        private void BtnAplicar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_origPath))
            {
                ActualizarEstado("Primero selecciona una imagen.", Colors.Orange);
                return;
            }

            try
            {
                // Mostrar progreso
                MostrarProgreso(true);
                ActualizarEstado("Aplicando filtros...", Colors.Blue);

                // Preparar ruta temporal para la imagen procesada
                _procPath = Path.Combine(
                    Path.GetTempPath(),
                    Guid.NewGuid() + Path.GetExtension(_origPath)
                );

                // Lectura de parámetros de filtro
                int grisFlag = chkGris.IsChecked == true ? 1 : 0;
                int blur = (int)sldBlur.Value;

                // Ruta absoluta al script Python
                string scriptPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "process_image.py"
                );

                if (!File.Exists(scriptPath))
                {
                    throw new FileNotFoundException("No se encontró el script de procesamiento de imágenes.");
                }

                // Configurar y lanzar el proceso Python
                var psi = new ProcessStartInfo("python",
                    $"\"{scriptPath}\" \"{_origPath}\" \"{_procPath}\" {grisFlag} {blur}")
                {
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };

                using var proc = Process.Start(psi);
                proc?.WaitForExit();

                // Verificar resultado
                if (proc?.ExitCode == 0 && File.Exists(_procPath))
                {
                    // Cargar imagen procesada
                    var bitmap = new BitmapImage(new Uri(_procPath));
                    imgPreview.Source = bitmap;

                    // Habilitar botón de guardar
                    btnGuardar.IsEnabled = true;
                    ActualizarEstado("¡Filtros aplicados correctamente! Ahora puedes guardar la imagen.", Colors.Green);
                }
                else
                {
                    var err = proc?.StandardError.ReadToEnd();
                    throw new Exception($"Error en el procesamiento: {err}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al aplicar filtros:\n{ex.Message}",
                               "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                ActualizarEstado("Error al aplicar filtros.", Colors.Red);
            }
            finally
            {
                MostrarProgreso(false);
            }
        }

        private async void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_procPath))
            {
                // Si no hay imagen procesada, usar la original
                if (string.IsNullOrEmpty(_origPath))
                {
                    MessageBox.Show("Primero selecciona una imagen.", "Atención",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                _procPath = _origPath;
            }

            try
            {
                // Mostrar progreso
                MostrarProgreso(true);
                ActualizarEstado("Subiendo imagen al almacenamiento...", Colors.Blue);

                // Obtener cliente y storage
                var client = await SupabaseService.Instance.GetClientAsync();
                var storage = client.Storage;

                // Construir la key remota
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(_procPath)}";
                var key = $"productos/images/{fileName}";

                // Subir imagen
                await storage
                      .From("imgproductos")
                      .Upload(_procPath, key);

                // Obtener URL pública
                PublicUrl = storage
                           .From("imgproductos")
                           .GetPublicUrl(key);

                ActualizarEstado("¡Imagen guardada exitosamente!", Colors.Green);

                MessageBox.Show("Imagen subida correctamente al almacenamiento en la nube.",
                               "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar la imagen:\n{ex.Message}",
                               "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                ActualizarEstado("Error al guardar la imagen.", Colors.Red);
            }
            finally
            {
                MostrarProgreso(false);
            }
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void ActualizarEstadoInterfaz()
        {
            // Estado inicial
            btnAplicar.IsEnabled = false;
            btnGuardar.IsEnabled = false;
            lblArchivo.Text = "Ningún archivo seleccionado";
            lblArchivo.Foreground = new SolidColorBrush(Color.FromRgb(0x6c, 0x75, 0x7d)); // Gris
        }

        private void ActualizarEstado(string mensaje, Color color)
        {
            lblEstado.Text = mensaje;
            lblEstado.Foreground = new SolidColorBrush(color);
        }

        private void MostrarProgreso(bool mostrar)
        {
            progressBar.Visibility = mostrar ? Visibility.Visible : Visibility.Collapsed;
            if (mostrar)
            {
                progressBar.IsIndeterminate = true;
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            // Limpiar archivos temporales
            try
            {
                if (!string.IsNullOrEmpty(_procPath) && File.Exists(_procPath))
                {
                    File.Delete(_procPath);
                }
            }
            catch
            {
                // Ignorar errores de limpieza
            }

            base.OnClosed(e);
        }
    }
}