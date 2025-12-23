using CapelloApp.Data.Interfaces;
using CapelloApp.Data.Models;
using CapelloApp.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Services
{
    public class HorasTecnicoService : IHorasTecnicoService
    {
        private readonly IHorasTecnicoRepository _repository;

        public HorasTecnicoService(IHorasTecnicoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<HoraTecnicoDto>> ObtenerHorasPorOrdenAsync(int cemcbt, int nrocbt)
        {
            return await _repository.GetByOrdenAsync(cemcbt, nrocbt);
        }

        public async Task<HoraTecnicoDto?> ObtenerPorIdAsync(int cemcbt, int nrocbt, int secuencia)
        {
            return await _repository.GetByIdAsync(cemcbt, nrocbt, secuencia);
        }

        public async Task<int> CrearHoraTecnicoAsync(HoraTecnicoCreateDto dto)
        {
            ValidarDatosCreacion(dto);
            return await _repository.CreateAsync(dto);
        }

        public async Task<bool> ActualizarHoraTecnicoAsync(HoraTecnicoUpdateDto dto)
        {
            ValidarDatosActualizacion(dto);
            return await _repository.UpdateAsync(dto);
        }

        public async Task<bool> EliminarHoraTecnicoAsync(int cemcbt, int nrocbt, int secuencia)
        {
            if (cemcbt <= 0 || nrocbt <= 0 || secuencia <= 0)
                throw new ArgumentException("Los datos de la hora técnico son inválidos");

            return await _repository.DeleteAsync(cemcbt, nrocbt, secuencia);
        }

        private void ValidarDatosCreacion(HoraTecnicoCreateDto dto)
        {
            if (dto.Cemcbt <= 0 || dto.Nrocbt <= 0)
                throw new ArgumentException("Los datos de la orden de servicio son inválidos");

            if (string.IsNullOrWhiteSpace(dto.NomTecnico))
                throw new ArgumentException("El nombre del técnico es obligatorio");

            if (dto.HsTecnico <= 0)
                throw new ArgumentException("Las horas deben ser mayor a 0");
        }

        private void ValidarDatosActualizacion(HoraTecnicoUpdateDto dto)
        {
            if (dto.Cemcbt <= 0 || dto.Nrocbt <= 0 || dto.Secuencia <= 0)
                throw new ArgumentException("Los datos de la hora técnico son inválidos");

            if (string.IsNullOrWhiteSpace(dto.NomTecnico))
                throw new ArgumentException("El nombre del técnico es obligatorio");

            if (dto.HsTecnico <= 0)
                throw new ArgumentException("Las horas deben ser mayor a 0");
        }
    }
}
