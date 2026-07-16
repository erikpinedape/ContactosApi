using System.Threading.Tasks;
using ContactosApi.DTOs;
using ContactosApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContactosApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ContactosController : ControllerBase
    {
        private readonly IContactoService _contactoService;

        public ContactosController(IContactoService contactoService)
        {
            _contactoService = contactoService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var contactos = await _contactoService.ObtenerTodosAsync();
            return Ok(contactos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var contacto = await _contactoService.ObtenerPorIdAsync(id);
            if (contacto == null) return NotFound(new { message = "Contacto no encontrado" });

            return Ok(contacto);
        }

        [HttpGet("buscar")]
        public async Task<IActionResult> Buscar([FromQuery] string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return BadRequest(new { message = "El texto de búsqueda es obligatorio" });

            var contactos = await _contactoService.BuscarAsync(texto);
            return Ok(contactos);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromForm] CrearContactoDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var nuevoContacto = await _contactoService.CrearAsync(dto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = nuevoContacto.Id }, nuevoContacto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromForm] ActualizarContactoDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var actualizado = await _contactoService.ActualizarAsync(id, dto);
            if (actualizado == null) return NotFound(new { message = "Contacto no encontrado" });

            return Ok(actualizado);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado = await _contactoService.EliminarAsync(id);
            if (!eliminado) return NotFound(new { message = "Contacto no encontrado" });

            return Ok(new { message = "Contacto eliminado exitosamente" });
        }
    }
}