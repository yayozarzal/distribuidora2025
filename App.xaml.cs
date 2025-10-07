// App.xaml.cs
using System.Windows;
using ProyectoDistribuidora2025.Views;

namespace ProyectoDistribuidora2025
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Deshabilitar el cierre automático cuando se cierra la ventana principal
            this.ShutdownMode = ShutdownMode.OnExplicitShutdown;

            MostrarLogin();
        }

        private void MostrarLogin()
        {
            var loginWindow = new LoginWindow();

            if (loginWindow.ShowDialog() == true)
            {
                // Si el login fue exitoso, abrir la ventana principal
                var mainWindow = new MainWindow(loginWindow.EmpleadoLogueado!);

                // Cambiar el modo de cierre para que se cierre con la ventana principal
                this.ShutdownMode = ShutdownMode.OnMainWindowClose;
                this.MainWindow = mainWindow;

                mainWindow.Show();
            }
            else
            {
                // Si se canceló el login, cerrar la aplicación
                this.Shutdown();
            }
        }

        // Método público para mostrar login desde MainWindow
        public void MostrarLoginDesdeMain()
        {
            // Cambiar modo de cierre nuevamente
            this.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            this.MainWindow = null;

            MostrarLogin();
        }
    }
}