using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaPOS.Modelos
{
    [Table("celulares")]
    public class Celular
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("marca")]
        public string Marca { get; set; } = "";

        [Column("modelo")]
        public string Modelo { get; set; } = "";

        [Column("almacenamiento")]
        public string Almacenamiento { get; set; } = "";

        [Column("color")]
        public string? Color { get; set; }

        [Column("imei1")]
        public string? Imei1 { get; set; }

        [Column("imei2")]
        public string? Imei2 { get; set; }

        [Column("costo")]
        public decimal Costo { get; set; }

        [Column("precio_venta")]
        public decimal PrecioVenta { get; set; }

        [Column("stock")]
        public int Stock { get; set; }

        [Column("estado")]
        public string Estado { get; set; } = "ACTIVO";

        [Column("fecha_ingreso")]
        public DateTime FechaIngreso { get; set; }
    }
}