using System;

namespace ContactosApi.DTOs
{
    public class LoginResponseDTO
    {
        public string Token { get; set; }
        public DateTime Expiracion { get; set; }
    }
}