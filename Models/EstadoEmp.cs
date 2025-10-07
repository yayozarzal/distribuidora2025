using Postgrest.Attributes;
using Postgrest.Models;

namespace ProyectoDistribuidora2025.Models
{
    [Table("estadoemp")]
    public class EstadoEmp : BaseModel
    {
        [PrimaryKey("idestemp")]
        [Column("idestemp")]
        public int IdEstado { get; set; }

        [Column("nomestaemp")]
        public string? NomEstaEmp { get; set; }
    }
}
