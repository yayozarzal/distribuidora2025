using Postgrest.Attributes;
using Postgrest.Models;
using System.Text.Json.Serialization;

namespace ProyectoDistribuidora2025.Models
{
    [Table("producto")]
    public class Producto : BaseModel
    {
        [PrimaryKey("idprod")]
        [Column("idprod")]
        [JsonPropertyName("idprod")]
        public string IdProd { get; set; } = null!;

        [Column("nomproducto")]
        public string? NomProducto { get; set; }

        [Column("estado")]
        public bool Estado { get; set; }

        [Column("imagen")]
        public string? Imagen { get; set; }

        [Column("idcategoria")]
        public int IdCategoria { get; set; }

        [Reference(typeof(Categoria), ReferenceAttribute.JoinType.Left, columnName: "idcategoria")]
        public Categoria? Categoria { get; set; }

        [Column("stock")]
        public int Stock { get; set; }

        [Column("descripcion")]
        public string? Descripcion { get; set; }

        [Column("preciounitario")]
        public decimal? PrecioUnitario { get; set; }

        [Column("preciomayor")]
        public decimal? PrecioMayor { get; set; }

        [Column("marca")]
        public string? Marca { get; set; }

        [Column("codbarras")]
        public long? CodBarras { get; set; }
    }
}
