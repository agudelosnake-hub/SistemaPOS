using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaPOS.Modelos
{
    [Table("ventas")]
    public class Venta
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("fecha_hora")]
        public DateTime FechaHora { get; set; }

        [Column("usuario_id")]
        public int UsuarioId { get; set; }

        [Column("subtotal")]
        public decimal Subtotal { get; set; }

        [Column("descuento")]
        public decimal Descuento { get; set; }

        [Column("total")]
        public decimal Total { get; set; }

        [Column("metodo_pago")]
        public string MetodoPago { get; set; } = "";

        [Column("estado")]
        public string Estado { get; set; } = "COMPLETADA";

        [Column("ingresado_a_caja")]
        public bool IngresadoACaja { get; set; } = false;
    }
}