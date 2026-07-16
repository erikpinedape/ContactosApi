using System;

namespace ContactosApi.DTOs
{
    public class ContactoDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public double Latitud { get; set; }
        public double Longitud { get; set; }
        public string RutaFotografia { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}