using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaPOS.Modelos
{
    [Table("caja")]
    public class Caja
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("fecha")]
        public string Fecha { get; set; } = DateTime.Today.ToString("yyyy-MM-dd");

        [Column("base_inicial")]
        public decimal BaseInicial { get; set; }

        [Column("estado")]
        public string Estado { get; set; } = "CERRADA";

        [Column("total_ventas_efectivo")]
        public decimal TotalVentasEfectivo { get; set; }

        [Column("total_gastos")]
        public decimal TotalGastos { get; set; }

        [Column("total_transferencias_ingresadas")]
        public decimal TotalTransferenciasIngresadas { get; set; } = 0;

        [Column("fecha_apertura")]
        public string? FechaApertura { get; set; }

        [Column("fecha_cierre")]
        public string? FechaCierre { get; set; }
    }
}