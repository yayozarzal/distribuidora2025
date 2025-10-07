using Postgrest.Attributes;
using Postgrest.Models;
using System.Text.Json.Serialization;

namespace ProyectoDistribuidora2025.Models
{
    [Table("empleado")]
    public class Empleado : BaseModel
    {
        [PrimaryKey("idempleado")]
        [Column("idempleado")]
        [JsonPropertyName("idempleado")]
        public string? IdEmpleado { get; set; }

        [Column("nombrecompleto")]
        public string? NombreCompleto { get; set; }

        [Column("usuario")]
        public string? Usuario { get; set; }

        [Column("password")]
        public string? Password { get; set; }

        [Column("estado")]
        public int IdEstado { get; set; }

        [Reference(typeof(EstadoEmp), ReferenceAttribute.JoinType.Left, columnName: "estado")]
        [JsonPropertyName("estado_detalle")] // ← evita que compita con "estado"
        public EstadoEmp? EstadoEmp { get; set; }

        [Column("telefono")]
        public string? Telefono { get; set; }

        [Column("email")]
        public string? Email { get; set; }

        [Column("idrol")]
        public int IdRol { get; set; }

        [Reference(typeof(Rol), ReferenceAttribute.JoinType.Left, columnName: "idrol")]
        public Rol? Rol { get; set; }
    }
}
