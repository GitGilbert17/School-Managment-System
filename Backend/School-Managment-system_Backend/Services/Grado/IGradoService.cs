using Microsoft.EntityFrameworkCore;
using School_Managment_system_Backend.Data;
using School_Managment_system_Backend.DTOs.Grado;
using School_Managment_system_Backend.Models;

namespace School_Managment_system_Backend.Services


{
    // =========================================================================
    // 1. CONTRATO / INTERFAZ DEL SERVICIO (IGradoService)
    // Define las operaciones que expondrá el servicio hacia los Controllers.
    // Usar una interfaz facilita la inyección de dependencias y pruebas/cambios.
    // =========================================================================
    public interface IGradoService
    {
        //Obtiene todos los grados en formato ligero (DTO de listado)
        Task<List<GradoListDTO?>> GetAllGradosAsync();

        //Obtiene un grado por su Id en formato detallado (DTO de detalle)
        Task<GradoDetalleDTO?> GetGradoByIdAsync(int id);

        // Crea un nuevo grado a partir de un DTO de creación y devuelve un resultado con estado y datos
        Task<(bool Ok, string Error, GradoDetalleDTO? Data)> CreateAsync(GradoCreateDTO dto);

        // Actualiza un grado existente a partir de su Id y un DTO de actualización, devolviendo un resultado con estado y datos
        Task<(bool Ok, string Error, GradoDetalleDTO? Data)> UpdateAsync(int id, GradoUpdateDTO dto);

        //Elimina un grado por su Id
        Task<(bool Ok, string Error)> DeleteAsync(int id);
    }
}
