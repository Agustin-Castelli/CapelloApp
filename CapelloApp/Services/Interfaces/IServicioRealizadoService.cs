using CapelloApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Services.Interfaces
{
    public interface IServicioRealizadoService
    {
        Task<ServicioRealizadoDto?> ObtenerPorIdAsync(int cemcbt, int nrocbt);
        Task<bool> ExisteAsync(int cemcbt, int nrocbt);
        Task<bool> GuardarAsync(ServicioRealizadoDto dto);
    }
}
