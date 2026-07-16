using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ContactosApi.DTOs;
using ContactosApi.Models;
using ContactosApi.Repositories.Interfaces;
using ContactosApi.Services.Interfaces;

namespace ContactosApi.Services.Implementations
{
    public class ContactoService : IContactoService
    {
        private readonly IContactoRepository _repository;
        private readonly IFileService _fileService;

        public ContactoService(IContactoRepository repository, IFileService fileService)
        {
            _repository = repository;
            _fileService = fileService;
        }

        public async Task<IEnumerable<ContactoDTO>> ObtenerTodosAsync()
        {
            var contactos = await _repository.ObtenerTodosAsync();
            return contactos.Select(MapearADTO);
        }

        public async Task<ContactoDTO?> ObtenerPorIdAsync(int id)
        {
            var contacto = await _repository.ObtenerPorIdAsync(id);
            return contacto != null ? MapearADTO(contacto) : null;
        }

        public async Task<IEnumerable<ContactoDTO>> BuscarAsync(string texto)
        {
            var contactos = await _repository.BuscarAsync(texto);
            return contactos.Select(MapearADTO);
        }

        public async Task<ContactoDTO> CrearAsync(CrearContactoDTO dto)
        {
            if (dto.Fotografia == null || dto.Fotografia.Length == 0)
                throw new ArgumentException("La fotografía es obligatoria.");

            var rutaFoto = await _fileService.GuardarFotografiaAsync(dto.Fotografia);

            var contacto = new Contacto
            {
                Nombre = dto.Nombre,
                Telefono = dto.Telefono,
                Latitud = dto.Latitud,
                Longitud = dto.Longitud,
                RutaFotografia = rutaFoto,
                FechaCreacion = DateTime.UtcNow
            };

            await _repository.AgregarAsync(contacto);
            return MapearADTO(contacto);
        }

        public async Task<ContactoDTO?> ActualizarAsync(int id, ActualizarContactoDTO dto)
        {
            var contacto = await _repository.ObtenerPorIdAsync(id);
            if (contacto == null) return null;

            contacto.Nombre = dto.Nombre;
            contacto.Telefono = dto.Telefono;
            contacto.Latitud = dto.Latitud;
            contacto.Longitud = dto.Longitud;

            if (dto.Fotografia != null && dto.Fotografia.Length > 0)
            {
                _fileService.EliminarFotografia(contacto.RutaFotografia);
                contacto.RutaFotografia = await _fileService.GuardarFotografiaAsync(dto.Fotografia);
            }

            await _repository.ActualizarAsync(contacto);
            return MapearADTO(contacto);
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var contacto = await _repository.ObtenerPorIdAsync(id);
            if (contacto == null) return false;

            _fileService.EliminarFotografia(contacto.RutaFotografia);
            await _repository.EliminarAsync(contacto);
            return true;
        }

        private ContactoDTO MapearADTO(Contacto c)
        {
            return new ContactoDTO
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Telefono = c.Telefono,
                Latitud = c.Latitud,
                Longitud = c.Longitud,
                RutaFotografia = c.RutaFotografia,
                FechaCreacion = c.FechaCreacion
            };
        }
    }
}