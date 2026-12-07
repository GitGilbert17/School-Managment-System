using Microsoft.EntityFrameworkCore;
using School_Managment_system_Backend.Data;
using School_Managment_system_Backend.DTOs.Grado;
using School_Managment_system_Backend.Models;

namespace School_Managment_system_Backend.Services.Grado
{
    // Implementa la lógica de negocio y mapeo entre Grado y sus DTOs
    public class GradoService : IGradoService
    {
        // Contexto de EF Core para consultar y guardar en SQL Server
        private readonly EscuelaDbContext _context;

        // Valores válidos para Nivel (coincide con el CHECK de la tabla Grados)
        private static readonly string[] NivelesValidos = { "Primaria", "Secundaria" };

        // Inyección de dependencias de EscuelaDbContext
        public GradoService(EscuelaDbContext context)
        {
            _context = context;
        }

        // Obtiene todos los grados proyectados a GradoListDTO
        public async Task<List<GradoListDTO>> GetAllAsync()
        {
            return await _context.Grados
                .AsNoTracking() // Solo lectura, no rastrea cambios en memoria
                .Select(g => new GradoListDTO
                {
                    Id = g.Id,
                    Nombre = g.Nombre,
                    Nivel = g.Nivel,
                    Activo = g.Activo
                })
                .ToListAsync();
        }

        // Busca un grado por Id y lo devuelve como GradoDetalleDTO
        public async Task<GradoDetalleDTO?> GetByIdAsync(int id)
        {
            return await _context.Grados
                .AsNoTracking()
                .Where(g => g.Id == id)
                .Select(g => new GradoDetalleDTO
                {
                    Id = g.Id,
                    Nombre = g.Nombre,
                    Nivel = g.Nivel,
                    Activo = g.Activo
                })
                .FirstOrDefaultAsync();
        }

        // Valida, crea el registro en SQL Server y devuelve el DTO con su nuevo Id
        public async Task<(bool Ok, string Error, GradoDetalleDTO? Data)> CreateAsync(GradoCreateDTO dto)
        {
            // Valida que el nombre no esté vacío
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return (false, "El nombre del grado es obligatorio.", null);

            // Valida que el nivel sea Primaria o Secundaria
            if (!NivelesValidos.Contains(dto.Nivel))
                return (false, "El nivel debe ser 'Primaria' o 'Secundaria'.", null);

            // Crea la entidad a partir del DTO de entrada
            var entity = new Grado
            {
                Nombre = dto.Nombre.Trim(),
                Nivel = dto.Nivel,
                Activo = dto.Activo
            };

            // Guarda en la base de datos
            _context.Grados.Add(entity);
            await _context.SaveChangesAsync();

            // Prepara el DTO de respuesta
            var result = new GradoDetalleDTO
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                Nivel = entity.Nivel,
                Activo = entity.Activo
            };

            return (true, string.Empty, result);
        }

        // Busca el grado, valida los datos y actualiza sus propiedades
        public async Task<(bool Ok, string Error)> UpdateAsync(int id, GradoUpdateDTO dto)
        {
            // Verifica si el grado existe
            var entity = await _context.Grados.FindAsync(id);
            if (entity == null)
                return (false, "Grado no encontrado.");

            // Valida campos obligatorios y reglas de negocio
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return (false, "El nombre del grado es obligatorio.");

            if (!NivelesValidos.Contains(dto.Nivel))
                return (false, "El nivel debe ser 'Primaria' o 'Secundaria'.");

            // Actualiza los valores
            entity.Nombre = dto.Nombre.Trim();
            entity.Nivel = dto.Nivel;
            entity.Activo = dto.Activo;

            // Persiste cambios en SQL Server
            await _context.SaveChangesAsync();
            return (true, string.Empty);
        }

        // Elimina un grado si existe en la base de datos
        public async Task<(bool Ok, string Error)> DeleteAsync(int id)
        {
            // Busca el grado por Id
            var entity = await _context.Grados.FindAsync(id);
            if (entity == null)
                return (false, "Grado no encontrado.");

            // Elimina y guarda cambios
            _context.Grados.Remove(entity);
            await _context.SaveChangesAsync();
            return (true, string.Empty);
        }
    }
}