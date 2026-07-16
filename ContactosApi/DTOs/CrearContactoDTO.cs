using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ContactosApi.DTOs
{
    public class CrearContactoDTO
    {
        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        public string Telefono { get; set; }

        [Required]
        public double Latitud { get; set; }

        [Required]
        public double Longitud { get; set; }

        [Required]
        public IFormFile Fotografia { get; set; }
    }
}