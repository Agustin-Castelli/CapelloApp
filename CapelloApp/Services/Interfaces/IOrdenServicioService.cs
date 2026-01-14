using CapelloApp.Data.Models;
using CapelloApp.Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Services.Interfaces
{
    public interface IOrdenServicioService
    {
        Task<IEnumerable<OrdenServicioDto>> ObtenerServiciosTecnicosAsync();
        Task<OrdenServicioDetailDto?> ObtenerPorIdAsync(int cemcbt, int nrocbt);
        Task<int> CrearOrdenServicioAsync(OrdenServicioCreateDto dto);
        Task<bool> ActualizarOrdenServicioAsync(OrdenServicioUpdateDto dto);
        Task<IEnumerable<Cliente>> ObtenerClientesAsync();
        Task<IEnumerable<TipoServicioDto>> ObtenerTiposDeServicioAsync();
        Task<IEnumerable<OrdenServicioDto>> ObtenerServiciosAnterioresAsync();
        Task<bool> MarcarComoTerminadoAsync(int cemcbt, int nrocbt);
    }
}
