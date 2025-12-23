using CapelloApp.Data.Interfaces;
using CapelloApp.Data.Models;
using CapelloApp.Data.Models.Entities;
using CapelloApp.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Services
{
    public class MaterialesUtilizadosService : IMaterialesUtilizadosService
    {
        private readonly IMaterialesUtilizadosRepository _repository;

        public MaterialesUtilizadosService(IMaterialesUtilizadosRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<MaterialUtilizadoDto>> ObtenerMaterialesPorOrdenAsync(int cemcbt, int nrocbt)
        {
            return await _repository.GetByOrdenAsync(cemcbt, nrocbt);
        }

        public async Task<MaterialUtilizadoDto?> ObtenerPorIdAsync(int cemcbt, int nrocbt, int secuencia)
        {
            return await _repository.GetByIdAsync(cemcbt, nrocbt, secuencia);
        }

        public async Task<int> CrearMaterialAsync(MaterialUtilizadoCreateDto dto)
        {
            ValidarDatosCreacion(dto);
            return await _repository.CreateAsync(dto);
        }

        public async Task<bool> ActualizarMaterialAsync(MaterialUtilizadoUpdateDto dto)
        {
            ValidarDatosActualizacion(dto);
            return await _repository.UpdateAsync(dto);
        }

        public async Task<bool> EliminarMaterialAsync(int cemcbt, int nrocbt, int secuencia)
        {
            if (cemcbt <= 0 || nrocbt <= 0 || secuencia <= 0)
                throw new ArgumentException("Los datos del material son inválidos");

            return await _repository.DeleteAsync(cemcbt, nrocbt, secuencia);
        }

        public async Task<IEnumerable<DescripcionMatUtiliz>> ObtenerArticulosAsync()
        {
            return await _repository.GetAllArticulosAsync();
        }

        private void ValidarDatosCreacion(MaterialUtilizadoCreateDto dto)
        {
            if (dto.Cemcbt <= 0 || dto.Nrocbt <= 0)
                throw new ArgumentException("Los datos de la orden de servicio son inválidos");

            if (string.IsNullOrWhiteSpace(dto.VariableCodArt))
                throw new ArgumentException("Debe seleccionar un artículo");

            if (dto.VariableCanArt <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a 0");
        }

        private void ValidarDatosActualizacion(MaterialUtilizadoUpdateDto dto)
        {
            if (dto.Cemcbt <= 0 || dto.Nrocbt <= 0 || dto.Secuencia <= 0)
                throw new ArgumentException("Los datos del material son inválidos");

            if (string.IsNullOrWhiteSpace(dto.VariableCodArt))
                throw new ArgumentException("Debe seleccionar un artículo");

            if (dto.VariableCanArt <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a 0");
        }
    }
}
