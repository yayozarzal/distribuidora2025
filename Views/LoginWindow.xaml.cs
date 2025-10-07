// Views/LoginWindow.xaml.cs
using System.Windows;
using System.Windows.Input;
using ProyectoDistribuidora2025.Services;
using ProyectoDistribuidora2025.Models;

namespace ProyectoDistribuidora2025.Views
{
    public partial class LoginWindow : Window
    {
        private readonly AuthService _authService;
        public Empleado? EmpleadoLogueado { get; private set; }

        public LoginWindow()
        {
            InitializeComponent();
            _authService = new AuthService();

            // Focus en el campo usuario al cargar
            Loaded += (s, e) => txtUsuario.Focus();
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            await RealizarLogin();
        }

        private async void TxtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                await RealizarLogin();
            }
        }

        private async Task RealizarLogin()
        {
            // Validar campos vacíos
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                MostrarMensaje("Por favor complete todos los campos", true);
                return;
            }

            // Deshabilitar botón y mostrar estado de carga
            btnLogin.IsEnabled = false;
            btnLogin.Content = "INICIANDO...";
            lblMensaje.Text = "";

            try
            {
                var resultado = await _authService.LoginAsync(txtUsuario.Text, txtPassword.Password);

                if (resultado.IsSuccess)
                {
                    EmpleadoLogueado = resultado.Empleado;
                    MostrarMensaje("Login exitoso. Bienvenido!", false);

                    // Esperar un poco para mostrar el mensaje
                    await Task.Delay(1000);

                    DialogResult = true;
                    Close();
                }
                else
                {
                    MostrarMensaje(resultado.Message!, true);
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje($"Error inesperado: {ex.Message}", true);
            }
            finally
            {
                // Rehabilitar botón
                btnLogin.IsEnabled = true;
                btnLogin.Content = "INICIAR SESIÓN";
            }
        }

        private void MostrarMensaje(string mensaje, bool esError)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.Foreground = new System.Windows.Media.SolidColorBrush(
                esError ? System.Windows.Media.Colors.Red : System.Windows.Media.Colors.Green);
        }
    }
}