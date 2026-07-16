using System.Threading.Tasks;
using ContactosApi.DTOs;

namespace ContactosApi.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDTO?> LoginAsync(LoginDTO dto);
    }
}