using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaPOS.Modelos
{
    [Table("gastos")]
    public class Gasto
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("caja_id")]
        public int CajaId { get; set; }

        [Column("concepto")]
        public string Concepto { get; set; } = "";

        [Column("monto")]
        public decimal Monto { get; set; }

        [Column("fecha_hora")]
        public string FechaHora { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    }
}