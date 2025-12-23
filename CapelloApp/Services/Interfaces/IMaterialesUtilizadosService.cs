using CapelloApp.Data.Models;
using CapelloApp.Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Services.Interfaces
{
    public interface IMaterialesUtilizadosService
    {
        Task<IEnumerable<MaterialUtilizadoDto>> ObtenerMaterialesPorOrdenAsync(int cemcbt, int nrocbt);
        Task<MaterialUtilizadoDto?> ObtenerPorIdAsync(int cemcbt, int nrocbt, int secuencia);
        Task<int> CrearMaterialAsync(MaterialUtilizadoCreateDto dto);
        Task<bool> ActualizarMaterialAsync(MaterialUtilizadoUpdateDto dto);
        Task<bool> EliminarMaterialAsync(int cemcbt, int nrocbt, int secuencia);
        Task<IEnumerable<DescripcionMatUtiliz>> ObtenerArticulosAsync();
    }
}
