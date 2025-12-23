using CapelloApp.Data.Models;
using CapelloApp.Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Data.Interfaces
{
    public interface IOrdenServicioRepository
    {
        Task<IEnumerable<OrdenServicioDto>> GetAllServiciosTecnicosAsync();
        Task<OrdenServicioDetailDto?> GetByIdAsync(int cemcbt, int nrocbt);
        Task<int> CreateAsync(OrdenServicioCreateDto dto);
        Task<bool> UpdateAsync(OrdenServicioUpdateDto dto);
        Task<IEnumerable<Cliente>> GetAllClientesAsync();
        Task<IEnumerable<OrdenServicioDto>> GetServiciosAnterioresAsync();
        Task<bool> MarcarComoTerminadoAsync(int cemcbt, int nrocbt);
    }
}
