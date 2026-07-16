using System;
using System.ComponentModel.DataAnnotations;

namespace ContactosApi.Models
{
    public class Contacto
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }

        [Required]
        public string Telefono { get; set; }

        [Required]
        public double Latitud { get; set; }

        [Required]
        public double Longitud { get; set; }

        [Required]
        public string RutaFotografia { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
