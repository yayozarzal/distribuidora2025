// Services/AuthService.cs
using System.Security.Cryptography;
using System.Text;
using ProyectoDistribuidora2025.Models;
using Supabase;

namespace ProyectoDistribuidora2025.Services
{
    public class AuthService
    {
        private readonly SupabaseService _supabaseService;

        public AuthService()
        {
            _supabaseService = SupabaseService.Instance;
        }

        public async Task<LoginResult> LoginAsync(string usuario, string password)
        {
            try
            {
                var client = await _supabaseService.GetClientAsync();

                // Hash de la contraseña
                string hashedPassword = HashPassword(password);

                // Buscar empleado por usuario, contraseña y estado activo usando filtros separados
                var response = await client
                    .From<Empleado>()
                    .Filter("usuario", Postgrest.Constants.Operator.Equals, usuario)
                    .Filter("password", Postgrest.Constants.Operator.Equals, hashedPassword)
                    .Filter("estado", Postgrest.Constants.Operator.Equals, 1)
                    .Get();

                if (response.Models.Count > 0)
                {
                    var empleado = response.Models.First();

                    // Obtener información del rol
                    var rolResponse = await client
                        .From<Rol>()
                        .Filter("idrol", Postgrest.Constants.Operator.Equals, empleado.IdRol.ToString())
                        .Get();

                    if (rolResponse.Models.Count > 0)
                    {
                        empleado.Rol = rolResponse.Models.First();
                    }

                    return new LoginResult
                    {
                        IsSuccess = true,
                        Message = "Login exitoso",
                        Empleado = empleado
                    };
                }
                else
                {
                    return new LoginResult
                    {
                        IsSuccess = false,
                        Message = "Usuario o contraseña incorrectos"
                    };
                }
            }
            catch (Exception ex)
            {
                return new LoginResult
                {
                    IsSuccess = false,
                    Message = $"Error al conectar: {ex.Message}"
                };
            }
        }

        public async Task<bool> CreateEmployeeAsync(Empleado empleado)
        {
            try
            {
                var client = await _supabaseService.GetClientAsync();

                // Hash de la contraseña antes de guardar
                empleado.Password = HashPassword(empleado.Password!);

                var response = await client
                    .From<Empleado>()
                    .Insert(empleado);

                return response.Models.Count > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
