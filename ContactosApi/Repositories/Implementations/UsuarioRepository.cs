using System.Threading.Tasks;
using ContactosApi.Data;
using ContactosApi.Models;
using ContactosApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ContactosApi.Repositories.Implementations
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly ApplicationDbContext _context;

        public UsuarioRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario?> ObtenerPorCredencialesAsync(string username, string password)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Username == username && u.Password == password);
        }
    }
}