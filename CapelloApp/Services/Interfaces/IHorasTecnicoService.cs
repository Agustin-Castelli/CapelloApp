using CapelloApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Services.Interfaces
{
    public interface IHorasTecnicoService
    {
        Task<IEnumerable<HoraTecnicoDto>> ObtenerHorasPorOrdenAsync(int cemcbt, int nrocbt);
        Task<HoraTecnicoDto?> ObtenerPorIdAsync(int cemcbt, int nrocbt, int secuencia);
        Task<int> CrearHoraTecnicoAsync(HoraTecnicoCreateDto dto);
        Task<bool> ActualizarHoraTecnicoAsync(HoraTecnicoUpdateDto dto);
        Task<bool> EliminarHoraTecnicoAsync(int cemcbt, int nrocbt, int secuencia);
    }
}
