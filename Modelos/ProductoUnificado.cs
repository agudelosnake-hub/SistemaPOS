namespace SistemaPOS.Modelos
{
    public class ProductoUnificado
    {
        public int Id { get; set; }
        public string Tipo { get; set; } = ""; // "Accesorio" o "Celular"
        public string Nombre { get; set; } = ""; // Nombre del accesorio o "Marca Modelo"
        public string Detalle { get; set; } = ""; // Categoría o Almacenamiento
        public string Referencia { get; set; } = ""; // Referencia o IMEI1
        public decimal Costo { get; set; }
        public decimal PrecioVenta { get; set; }
        public int Stock { get; set; }
        public string Estado { get; set; } = "ACTIVO";

        // Para identificar el tipo original
        public bool EsCelular { get; set; }
    }
}