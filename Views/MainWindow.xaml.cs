using System.Windows;
using ProyectoDistribuidora2025.Models;
using ProyectoDistribuidora2025.Views;

namespace ProyectoDistribuidora2025
{
    public partial class MainWindow : Window
    {
        public Empleado? EmpleadoActual { get; set; }

        public MainWindow()
        {
            InitializeComponent();
        }

        public MainWindow(Empleado empleado) : this()
        {
            EmpleadoActual = empleado;
            CargarDatosUsuario();
        }

        private void CargarDatosUsuario()
        {
            if (EmpleadoActual != null)
            {
                lblUsuarioLogueado.Text = $"Bienvenido: {EmpleadoActual.NombreCompleto} ({EmpleadoActual.Rol?.NomRol})";

                // Verificar permisos según el rol del usuario
                VerificarPermisos();
            }
        }

        private void VerificarPermisos()
        {
            // Aquí puedes implementar la lógica de permisos según el rol
            // Por ejemplo, solo administradores pueden gestionar empleados
            if (EmpleadoActual?.Rol?.NomRol?.ToLower() != "administrador")
            {
                btnEmpleados.IsEnabled = false;
                btnEmpleados.ToolTip = "No tiene permisos para acceder a este módulo";
            }
        }

        private void BtnEmpleados_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var empleadosWindow = new EmpleadosWindow();
                empleadosWindow.Owner = this; // Establecer como ventana padre
                empleadosWindow.ShowDialog(); // Mostrar como modal
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al abrir la ventana de empleados: {ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnProductos_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var productosWindow = new ProductosWindow
                {
                    Owner = this
                };
                productosWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al abrir la ventana de productos: {ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            var resultado = MessageBox.Show(
                "¿Está seguro que desea cerrar sesión?",
                "Confirmar",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Yes)
            {
                // Cerrar ventana actual
                this.Close();
         
                ((App)Application.Current).MostrarLoginDesdeMain();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}