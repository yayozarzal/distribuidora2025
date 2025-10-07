using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ProyectoDistribuidora2025.Models;
using ProyectoDistribuidora2025.Services;

namespace ProyectoDistribuidora2025.Views
{
    public partial class EmpleadosWindow : Window
    {
        private readonly EmpleadoService _empleadoService;
        private ObservableCollection<Empleado> _empleados;
        private ObservableCollection<Empleado> _empleadosFiltrados;
        private List<Rol> _roles;
        private List<EstadoEmp> _estados;
        private bool _esNuevo = false;
        private Empleado? _empleadoSeleccionado;


        public EmpleadosWindow()
        {
            InitializeComponent();
            _empleadoService = new EmpleadoService();
            _empleados = new ObservableCollection<Empleado>();
            _empleadosFiltrados = new ObservableCollection<Empleado>();
            _roles = new List<Rol>();

            Loaded += EmpleadosWindow_Loaded;

            // Mantener siempre readonly
            txtIdEmpleado.IsEnabled = false;
        }

        private async void EmpleadosWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await CargarDatos();
        }

        private async Task CargarDatos()
        {
            try
            {
                lblMensaje.Text = "Cargando datos...";
                lblMensaje.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Blue);

                _roles = await _empleadoService.GetAllRolesAsync();
                cmbRol.ItemsSource = _roles;
                _estados = await _empleadoService.GetAllEstadosAsync();
                cmbEstado.ItemsSource = _estados;
                _empleados = await _empleadoService.GetAllEmpleadosAsync();
                _empleadosFiltrados = new ObservableCollection<Empleado>(_empleados);
                dgEmpleados.ItemsSource = _empleadosFiltrados;

                ActualizarInfoEmpleados();
                LimpiarMensaje();
            }
            catch (Exception ex)
            {
                MostrarMensaje($"Error al cargar datos: {ex.Message}", true);
            }
        }

        private void TxtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            FiltrarEmpleados();
        }

        private void FiltrarEmpleados()
        {
            var filtro = txtBuscar.Text.ToLower();

            if (string.IsNullOrWhiteSpace(filtro))
                _empleadosFiltrados = new ObservableCollection<Empleado>(_empleados);
            else
            {
                var list = _empleados.Where(emp =>
                    emp.NombreCompleto?.ToLower().Contains(filtro) == true ||
                    emp.Usuario?.ToLower().Contains(filtro) == true ||
                    emp.Email?.ToLower().Contains(filtro) == true ||
                    emp.IdEmpleado?.ToLower().Contains(filtro) == true)
                    .ToList();

                _empleadosFiltrados = new ObservableCollection<Empleado>(list);
            }

            dgEmpleados.ItemsSource = _empleadosFiltrados;
            ActualizarInfoEmpleados();
        }

        private void DgEmpleados_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Al cambiar la selección, guardamos el objeto entero
            _empleadoSeleccionado = dgEmpleados.SelectedItem as Empleado;

            btnEditar.IsEnabled = _empleadoSeleccionado != null;
            btnEliminar.IsEnabled = _empleadoSeleccionado != null;
        }

        private void MostrarEmpleadoEnFormulario(Empleado empleado)
        {
            txtIdEmpleado.Text = empleado.IdEmpleado ?? string.Empty;
            txtNombreCompleto.Text = empleado.NombreCompleto;
            txtUsuario.Text = empleado.Usuario;
            txtEmail.Text = empleado.Email;
            txtTelefono.Text = empleado.Telefono;
            cmbRol.SelectedValue = empleado.IdRol;
            cmbEstado.SelectedValue = empleado.IdEstado; // Usar IdEstado
            txtPassword.Password = string.Empty;
            lblTituloFormulario.Text = "Información del Empleado";
        }

        private void BtnNuevo_Click(object sender, RoutedEventArgs e) => IniciarNuevoEmpleado();

        private void IniciarNuevoEmpleado()
        {
            _esNuevo = true;
            _empleadoSeleccionado = null;
            LimpiarFormulario();
            HabilitarFormulario(true);
            lblTituloFormulario.Text = "Nuevo Empleado";
            LimpiarMensaje();
        }

        private void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            if (_empleadoSeleccionado == null)
            {
                MostrarMensaje("Seleccione un empleado para editar", true);
                return;
            }

            _esNuevo = false;
            txtIdEmpleado.Text = _empleadoSeleccionado.IdEmpleado!;
            txtNombreCompleto.Text = _empleadoSeleccionado.NombreCompleto;
            txtUsuario.Text = _empleadoSeleccionado.Usuario;
            txtEmail.Text = _empleadoSeleccionado.Email;
            txtTelefono.Text = _empleadoSeleccionado.Telefono;
            cmbRol.SelectedValue = _empleadoSeleccionado.IdRol;
            cmbEstado.SelectedValue = _empleadoSeleccionado.IdEstado; // Usar IdEstado
            txtPassword.Password = "";

            HabilitarFormulario(true);
            lblTituloFormulario.Text = $"Editando: {_empleadoSeleccionado.NombreCompleto}";
            btnGuardar.IsEnabled = true;
            btnCancelar.IsEnabled = true;
        }

        private void IniciarEdicionEmpleado(Empleado empleado)
        {
            _esNuevo = false;
            _empleadoSeleccionado = empleado;
            MostrarEmpleadoEnFormulario(empleado);
            HabilitarFormulario(true);
            lblTituloFormulario.Text = $"Editando: {empleado.NombreCompleto}";
            LimpiarMensaje();
        }

        private async void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidarFormulario()) return;

            btnGuardar.IsEnabled = false;
            btnGuardar.Content = "Guardando…";

            bool éxito;
            if (_esNuevo)
            {
                // ya tienes CreateEmpleadoAsync tal como está
                var nuevo = CrearEmpleadoDesdeFormulario();
                éxito = await _empleadoService.CreateEmpleadoAsync(nuevo);
            }
            else
            {
                // Llamamos a un método dedicado a actualizar al empleado seleccionado
                éxito = await ActualizarEmpleadoSeleccionadoAsync();
            }

            if (éxito)
            {
                MostrarMensaje(_esNuevo
                    ? "Empleado creado exitosamente"
                    : "Empleado actualizado exitosamente", false);

                await CargarDatos();
                CancelarEdicion();
            }
            else
            {
                MostrarMensaje("Error al guardar el empleado", true);
            }

            btnGuardar.IsEnabled = true;
            btnGuardar.Content = "💾 Guardar";
        }


        private void BtnCancelar_Click(object sender, RoutedEventArgs e) => CancelarEdicion();

        private void CancelarEdicion()
        {
            HabilitarFormulario(false);
            LimpiarFormulario();
            lblTituloFormulario.Text = "Información del Empleado";
            _esNuevo = false;
            _empleadoSeleccionado = null;
            LimpiarMensaje();
        }

        private async void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            var seleccionado = dgEmpleados.SelectedItem as Empleado;
            if (seleccionado == null)
            {
                MostrarMensaje("Seleccione un empleado para eliminar", true);
                return;
            }

            var confirm = MessageBox.Show(
                $"¿Está seguro que desea eliminar al empleado {seleccionado.NombreCompleto}?",
                "Confirmar Eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm == MessageBoxResult.Yes)
            {
                var eliminado = await _empleadoService.DeleteEmpleadoAsync(seleccionado.IdEmpleado!);
                if (eliminado)
                {
                    MostrarMensaje("Empleado eliminado exitosamente", false);
                    await CargarDatos();
                    CancelarEdicion();
                }
                else
                {
                    MostrarMensaje("Error al eliminar empleado", true);
                }
            }
        }

        private async void BtnRefrescar_Click(object sender, RoutedEventArgs e)
        {
            await CargarDatos();
            CancelarEdicion();
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e) => Close();

        private bool ValidarFormulario()
        {
            if (string.IsNullOrWhiteSpace(txtNombreCompleto.Text))
            {
                MostrarMensaje("El nombre completo es requerido", true);
                txtNombreCompleto.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MostrarMensaje("El usuario es requerido", true);
                txtUsuario.Focus();
                return false;
            }

            if (_esNuevo && string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                MostrarMensaje("La contraseña es requerida para nuevos empleados", true);
                txtPassword.Focus();
                return false;
            }

            if (cmbRol.SelectedValue == null)
            {
                MostrarMensaje("Debe seleccionar un rol", true);
                cmbRol.Focus();
                return false;
            }

            if (cmbEstado.SelectedValue == null) // Cambiar validación
            {
                MostrarMensaje("Debe seleccionar un estado", true);
                cmbEstado.Focus();
                return false;
            }

            return true;
        }

        private Empleado CrearEmpleadoDesdeFormulario()
        {
            return new Empleado
            {
                // Esto es lo único que faltaba:
                IdEmpleado = Guid.NewGuid().ToString(),
                NombreCompleto = txtNombreCompleto.Text.Trim(),
                Usuario = txtUsuario.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                IdRol = (int)cmbRol.SelectedValue!,
                IdEstado = (int)cmbEstado.SelectedValue!,
                Password = !string.IsNullOrWhiteSpace(txtPassword.Password)
                                   ? txtPassword.Password
                                   : null
            };
        }

        /// <summary>
        /// Toma el objeto _empleadoSeleccionado, le aplica los cambios desde los TextBoxes
        /// y llama al servicio para hacer el UPDATE.
        /// </summary>
        private async Task<bool> ActualizarEmpleadoSeleccionadoAsync()
        {
            if (_empleadoSeleccionado == null)
                return false;

            _empleadoSeleccionado.NombreCompleto = txtNombreCompleto.Text.Trim();
            _empleadoSeleccionado.Usuario = txtUsuario.Text.Trim();
            _empleadoSeleccionado.Email = txtEmail.Text.Trim();
            _empleadoSeleccionado.Telefono = txtTelefono.Text.Trim();
            _empleadoSeleccionado.IdRol = (int)cmbRol.SelectedValue!;
            _empleadoSeleccionado.IdEstado = (int)cmbEstado.SelectedValue!; // Usar IdEstado

            if (!string.IsNullOrWhiteSpace(txtPassword.Password))
                _empleadoSeleccionado.Password = txtPassword.Password;

            var ok = await _empleadoService.UpdateEmpleadoAsync(_empleadoSeleccionado);
            dgEmpleados.Items.Refresh();
            return ok;
        }

        private void HabilitarFormulario(bool habilitar)
        {
            txtNombreCompleto.IsEnabled = habilitar;
            txtUsuario.IsEnabled = habilitar;
            txtPassword.IsEnabled = habilitar;
            txtEmail.IsEnabled = habilitar;
            txtTelefono.IsEnabled = habilitar;
            cmbRol.IsEnabled = habilitar;
            cmbEstado.IsEnabled = habilitar;
            btnGuardar.IsEnabled = habilitar;
            btnCancelar.IsEnabled = habilitar;
        }

        private void LimpiarFormulario()
        {
            txtNombreCompleto.Text = string.Empty;
            txtUsuario.Text = string.Empty;
            txtPassword.Password = string.Empty;
            txtEmail.Text = string.Empty;
            txtTelefono.Text = string.Empty;
            cmbRol.SelectedIndex = -1;
            cmbEstado.SelectedIndex = 0; // Esto seleccionará "Activo" por defecto
        }

        private void ActualizarInfoEmpleados() =>
            lblInfo.Text = $"Total de empleados: {_empleadosFiltrados.Count}";

        private void MostrarMensaje(string mensaje, bool esError)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.Foreground = new System.Windows.Media.SolidColorBrush(
                esError ? System.Windows.Media.Colors.Red : System.Windows.Media.Colors.Green);
        }

        private void LimpiarMensaje() => lblMensaje.Text = string.Empty;
    }
}
