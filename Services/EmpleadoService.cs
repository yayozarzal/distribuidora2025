using ProyectoDistribuidora2025.Models;
using Supabase;
using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text;
using System.Windows;

namespace ProyectoDistribuidora2025.Services
{
    public class EmpleadoService
    {
        private readonly SupabaseService _supabaseService;

        public EmpleadoService()
            => _supabaseService = SupabaseService.Instance;

        public async Task<ObservableCollection<Empleado>> GetAllEmpleadosAsync()
        {
            try
            {
                var client = await _supabaseService.GetClientAsync();
                var response = await client.From<Empleado>().Get();

                var list = new ObservableCollection<Empleado>();
                foreach (var e in response.Models)
                {
                    // 1) Traer rol
                    var rolResp = await client
                        .From<Rol>()
                        .Filter("idrol", Postgrest.Constants.Operator.Equals, e.IdRol.ToString())
                        .Get();
                    if (rolResp.Models.Any())
                        e.Rol = rolResp.Models.First();

                    // 2) Traer estado
                    var estResp = await client
                        .From<EstadoEmp>()
                        .Filter("idestemp", Postgrest.Constants.Operator.Equals, e.IdEstado.ToString())
                        .Get();
                    if (estResp.Models.Any())
                        e.EstadoEmp = estResp.Models.First();

                    list.Add(e);
                }

                return list;
            }
            catch
            {
                return new ObservableCollection<Empleado>();
            }
        }

        public async Task<List<Rol>> GetAllRolesAsync()
        {
            try
            {
                var client = await _supabaseService.GetClientAsync();
                var response = await client.From<Rol>().Get();
                return response.Models.ToList();
            }
            catch
            {
                return new List<Rol>();
            }
        }

        public async Task<bool> CreateEmpleadoAsync(Empleado empleado)
        {
            try
            {
                var client = await _supabaseService.GetClientAsync();

                // Hash de la contraseña
                empleado.Password = HashPassword(empleado.Password!);

                // No serializar propiedades de navegación
                empleado.Rol = null;
                empleado.EstadoEmp = null;

                // (tu lógica EMP### aquí…)

                var response = await client
                    .From<Empleado>()
                    .Insert(empleado);

                return response.Models.Count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear empleado: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateEmpleadoAsync(Empleado empleado)
        {
            try
            {
                var client = await _supabaseService.GetClientAsync();

                if (!string.IsNullOrEmpty(empleado.Password))
                    empleado.Password = HashPassword(empleado.Password);

                // No serializar propiedades de navegación
                empleado.Rol = null;
                empleado.EstadoEmp = null;

                var response = await client
                    .From<Empleado>()
                    .Where(x => x.IdEmpleado == empleado.IdEmpleado)
                    .Update(empleado);

                return response.Models.Count > 0;
            }
            catch
            {
                return false;
            }
        }


        public async Task<bool> DeleteEmpleadoAsync(string idEmpleado)
        {
            try
            {
                var client = await _supabaseService.GetClientAsync();

                // Ejecuta el DELETE, no devuelve nada que asignar
                await client
                    .From<Empleado>()
                    .Where(x => x.IdEmpleado == idEmpleado)
                    .Delete();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ExisteEmpleadoAsync(string idEmpleado)
        {
            try
            {
                var client = await _supabaseService.GetClientAsync();
                var resp = await client
                    .From<Empleado>()
                    .Filter("idempleado", Postgrest.Constants.Operator.Equals, idEmpleado)
                    .Get();

                return resp.Models.Any();
            }
            catch
            {
                return false;
            }
        }
        
        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return string.Concat(bytes.Select(b => b.ToString("x2")));
        }

        public async Task<List<EstadoEmp>> GetAllEstadosAsync()
        {
            try
            {
                var client = await _supabaseService.GetClientAsync();
                var response = await client.From<EstadoEmp>().Get();
                return response.Models.ToList();
            }
            catch
            {
                return new List<EstadoEmp>();
            }
        }
    }
}
