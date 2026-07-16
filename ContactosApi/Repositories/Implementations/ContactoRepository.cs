using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ContactosApi.Data;
using ContactosApi.Models;
using ContactosApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ContactosApi.Repositories.Implementations
{
    public class ContactoRepository : IContactoRepository
    {
        private readonly ApplicationDbContext _context;

        public ContactoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Contacto>> ObtenerTodosAsync()
        {
            return await _context.Contactos.ToListAsync();
        }

        public async Task<Contacto?> ObtenerPorIdAsync(int id)
        {
            return await _context.Contactos.FindAsync(id);
        }

        public async Task<IEnumerable<Contacto>> BuscarAsync(string texto)
        {
            return await _context.Contactos
                .Where(c => c.Nombre.Contains(texto) || c.Telefono.Contains(texto))
                .ToListAsync();
        }

        public async Task AgregarAsync(Contacto contacto)
        {
            await _context.Contactos.AddAsync(contacto);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Contacto contacto)
        {
            _context.Contactos.Update(contacto);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(Contacto contacto)
        {
            _context.Contactos.Remove(contacto);
            await _context.SaveChangesAsync();
        }
    }
}