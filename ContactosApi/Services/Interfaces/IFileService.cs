using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace ContactosApi.Services.Interfaces
{
    public interface IFileService
    {
        Task<string> GuardarFotografiaAsync(IFormFile archivo);
        void EliminarFotografia(string rutaArchivo);
    }
}