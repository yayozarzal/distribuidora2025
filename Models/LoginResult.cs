// Models/LoginResult.cs
namespace ProyectoDistribuidora2025.Models
{
    public class LoginResult
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public Empleado? Empleado { get; set; }
    }
}