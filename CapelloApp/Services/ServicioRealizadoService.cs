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
    public class ServicioRealizadoService : IServicioRealizadoService
    {
        private readonly IServicioRealizadoRepository _repository;

        public ServicioRealizadoService(IServicioRealizadoRepository repository)
        {
            _repository = repository;
        }

        public async Task<ServicioRealizadoDto?> ObtenerPorIdAsync(int cemcbt, int nrocbt)
        {
            return await _repository.GetByIdAsync(cemcbt, nrocbt);
        }

        public async Task<bool> ExisteAsync(int cemcbt, int nrocbt)
        {
            return await _repository.ExistsAsync(cemcbt, nrocbt);
        }

        public async Task<bool> GuardarAsync(ServicioRealizadoDto dto)
        {
            ValidarDatos(dto);

            var existe = await _repository.ExistsAsync(dto.Cemcbt, dto.Nrocbt);

            if (existe)
            {
                return await _repository.UpdateAsync(dto);
            }
            else
            {
                return await _repository.CreateAsync(dto);
            }
        }

        private void ValidarDatos(ServicioRealizadoDto dto)
        {
            if (dto.Cemcbt <= 0 || dto.Nrocbt <= 0)
                throw new ArgumentException("Los datos de la orden de servicio son inválidos");

            if (string.IsNullOrWhiteSpace(dto.NumeroSerie))
                throw new ArgumentException("El número de serie es obligatorio");
        }
    }
}
