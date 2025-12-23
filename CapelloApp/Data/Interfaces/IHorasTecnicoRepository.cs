using CapelloApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Data.Interfaces
{
    public interface IHorasTecnicoRepository
    {
        Task<IEnumerable<HoraTecnicoDto>> GetByOrdenAsync(int cemcbt, int nrocbt);
        Task<HoraTecnicoDto?> GetByIdAsync(int cemcbt, int nrocbt, int secuencia);
        Task<int> CreateAsync(HoraTecnicoCreateDto dto);
        Task<bool> UpdateAsync(HoraTecnicoUpdateDto dto);
        Task<bool> DeleteAsync(int cemcbt, int nrocbt, int secuencia);
    }
}
