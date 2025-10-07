// Models/Categoria.cs
using Postgrest.Attributes;
using Postgrest.Models;

namespace ProyectoDistribuidora2025.Models
{
    [Table("categoria")]
    public class Categoria : BaseModel
    {
        [PrimaryKey("idcategoria")]
        [Column("idcategoria")]
        public int IdCategoria { get; set; }

        [Column("nomcategoria")]
        public string? NomCategoria { get; set; }
    }
}
