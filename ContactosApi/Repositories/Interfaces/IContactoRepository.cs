using System.Collections.Generic;
using System.Threading.Tasks;
using ContactosApi.Models;

namespace ContactosApi.Repositories.Interfaces
{
    public interface IContactoRepository
    {
        Task<IEnumerable<Contacto>> ObtenerTodosAsync();
        Task<Contacto?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Contacto>> BuscarAsync(string texto);
        Task AgregarAsync(Contacto contacto);
        Task ActualizarAsync(Contacto contacto);
        Task EliminarAsync(Contacto contacto);
    }
}