using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaPOS.Modelos
{
    [Table("productos")]
    public class Producto
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("codigo_barras")]
        public string? CodigoBarras { get; set; }

        [Column("referencia")]
        public string Referencia { get; set; } = "";

        [Column("nombre")]
        public string Nombre { get; set; } = "";

        [Column("categoria_id")]
        public int CategoriaId { get; set; }

        [Column("marca")]
        public string? Marca { get; set; }

        [Column("costo")]
        public decimal Costo { get; set; }

        [Column("precio_venta")]
        public decimal PrecioVenta { get; set; }

        [Column("stock")]
        public int Stock { get; set; }

        [Column("stock_minimo")]
        public int StockMinimo { get; set; } = 5;

        [Column("estado")]
        public string Estado { get; set; } = "ACTIVO";
    }
}