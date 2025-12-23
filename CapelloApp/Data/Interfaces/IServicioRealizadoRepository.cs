using CapelloApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Data.Interfaces
{
    public interface IServicioRealizadoRepository
    {
        Task<ServicioRealizadoDto?> GetByIdAsync(int cemcbt, int nrocbt);
        Task<bool> ExistsAsync(int cemcbt, int nrocbt);
        Task<bool> CreateAsync(ServicioRealizadoDto dto);
        Task<bool> UpdateAsync(ServicioRealizadoDto dto);
    }
}
