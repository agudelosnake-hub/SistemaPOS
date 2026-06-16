using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaPOS.Modelos
{
    [Table("usuarios")]
    public class Usuario
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("nombre_completo")]
        public string NombreCompleto { get; set; } = "";

        [Column("usuario")]
        public string NombreUsuario { get; set; } = "";

        [Column("password")]
        public string Password { get; set; } = "";

        [Column("rol_id")]
        public int RolId { get; set; }

        [Column("estado")]
        public string Estado { get; set; } = "ACTIVO";

        [ForeignKey("RolId")]
        public virtual Rol? Rol { get; set; }
    }
}