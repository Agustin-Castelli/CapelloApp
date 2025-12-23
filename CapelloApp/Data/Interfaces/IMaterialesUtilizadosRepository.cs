using CapelloApp.Data.Models;
using CapelloApp.Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Data.Interfaces
{
    public interface IMaterialesUtilizadosRepository
    {
        // Materiales de una orden específica
        Task<IEnumerable<MaterialUtilizadoDto>> GetByOrdenAsync(int cemcbt, int nrocbt);

        // Material específico por PK completa
        Task<MaterialUtilizadoDto?> GetByIdAsync(int cemcbt, int nrocbt, int secuencia);

        // CRUD
        Task<int> CreateAsync(MaterialUtilizadoCreateDto dto);
        Task<bool> UpdateAsync(MaterialUtilizadoUpdateDto dto);
        Task<bool> DeleteAsync(int cemcbt, int nrocbt, int secuencia);

        // Catálogo de artículos
        Task<IEnumerable<DescripcionMatUtiliz>> GetAllArticulosAsync();
    }
}
