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
    public class MasDatosService : IMasDatosService
    {
        private readonly IMasDatosRepository _repository;

        public MasDatosService(IMasDatosRepository repository)
        {
            _repository = repository;
        }

        public async Task<MasDatosDto?> ObtenerPorIdAsync(int cemcbt, int nrocbt)
        {
            return await _repository.GetByIdAsync(cemcbt, nrocbt);
        }

        public async Task<bool> ExisteAsync(int cemcbt, int nrocbt)
        {
            return await _repository.ExistsAsync(cemcbt, nrocbt);
        }

        public async Task<bool> GuardarAsync(MasDatosCreateUpdateDto dto)
        {
            // Validaciones de negocio
            ValidarDatos(dto);

            // Verificar si existe para decidir entre Create o Update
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

        private void ValidarDatos(MasDatosCreateUpdateDto dto)
        {
            if (dto.Cemcbt <= 0 || dto.Nrocbt <= 0)
                throw new ArgumentException("Los datos de la orden de servicio son inválidos");

            if (string.IsNullOrWhiteSpace(dto.NumeroSerie))
                throw new ArgumentException("El número de serie es obligatorio");
        }
    }
}
