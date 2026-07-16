using System.ComponentModel.DataAnnotations;

namespace ContactosApi.DTOs
{
    public class LoginDTO
    {
        [Required]
        public string Usuario { get; set; }

        [Required]
        public string Password { get; set; }
    }
}