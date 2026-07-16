using System.Collections.Generic;
using System.Threading.Tasks;
using ContactosApi.DTOs;

namespace ContactosApi.Services.Interfaces
{
    public interface IContactoService
    {
        Task<IEnumerable<ContactoDTO>> ObtenerTodosAsync();
        Task<ContactoDTO?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<ContactoDTO>> BuscarAsync(string texto);
        Task<ContactoDTO> CrearAsync(CrearContactoDTO dto);
        Task<ContactoDTO?> ActualizarAsync(int id, ActualizarContactoDTO dto);
        Task<bool> EliminarAsync(int id);
    }
}