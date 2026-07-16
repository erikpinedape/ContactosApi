using System.Threading.Tasks;
using ContactosApi.Models;

namespace ContactosApi.Repositories.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> ObtenerPorCredencialesAsync(string username, string password);
    }
}