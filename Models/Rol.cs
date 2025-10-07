// Models/Rol.cs
using Postgrest.Attributes;
using Postgrest.Models;

namespace ProyectoDistribuidora2025.Models
{
    [Table("rol")]
    public class Rol : BaseModel
    {
        [PrimaryKey("idrol")]
        public int IdRol { get; set; }

        [Column("nomrol")]
        public string? NomRol { get; set; }

        [Column("permisos")]
        public string? Permisos { get; set; }
    }
}
