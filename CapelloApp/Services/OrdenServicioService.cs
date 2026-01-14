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
    public class OrdenServicioService : IOrdenServicioService
    {
        private readonly IOrdenServicioRepository _repository;
        private readonly ITiposDeServicioRepository _tiposDeServicioRepository;

        public OrdenServicioService(IOrdenServicioRepository repository, ITiposDeServicioRepository tiposDeServicioRepository)
        {
            _repository = repository;
            _tiposDeServicioRepository = tiposDeServicioRepository;
        }

        public async Task<IEnumerable<OrdenServicioDto>> ObtenerServiciosTecnicosAsync()
        {
            // Acá podemos agregar lógica de negocio adicional si es necesario
            // Por ahora solo delegamos al repositorio
            return await _repository.GetAllServiciosTecnicosAsync();
        }

        public async Task<OrdenServicioDetailDto?> ObtenerPorIdAsync(int cemcbt, int nrocbt)
        {
            return await _repository.GetByIdAsync(cemcbt, nrocbt);
        }

        public async Task<int> CrearOrdenServicioAsync(OrdenServicioCreateDto dto)
        {
            // Aquí podés agregar validaciones de negocio
            ValidarDatosCreacion(dto);

            return await _repository.CreateAsync(dto);
        }

        public async Task<bool> ActualizarOrdenServicioAsync(OrdenServicioUpdateDto dto)
        {
            // Aquí podés agregar validaciones de negocio
            ValidarDatosActualizacion(dto);

            return await _repository.UpdateAsync(dto);
        }

        public async Task<IEnumerable<Cliente>> ObtenerClientesAsync()
        {
            return await _repository.GetAllClientesAsync();
        }

        public async Task<IEnumerable<TipoServicioDto>> ObtenerTiposDeServicioAsync()
        {
            return await _tiposDeServicioRepository.GetAllAsync();
        }

        public async Task<IEnumerable<OrdenServicioDto>> ObtenerServiciosAnterioresAsync()
        {
            return await _repository.GetServiciosAnterioresAsync();
        }

        private void ValidarDatosCreacion(OrdenServicioCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NumeroSerie))
                throw new ArgumentException("El número de serie es obligatorio");

            if (string.IsNullOrWhiteSpace(dto.Dominio))
                throw new ArgumentException("El dominio es obligatorio");

            if (dto.IdCliente <= 0)
                throw new ArgumentException("Debe seleccionar un cliente");
        }

        private void ValidarDatosActualizacion(OrdenServicioUpdateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NumeroSerie))
                throw new ArgumentException("El número de serie es obligatorio");

            if (string.IsNullOrWhiteSpace(dto.Dominio))
                throw new ArgumentException("El dominio es obligatorio");

            if (dto.IdCliente <= 0)
                throw new ArgumentException("Debe seleccionar un cliente");
        }
        public async Task<bool> MarcarComoTerminadoAsync(int cemcbt, int nrocbt)
        {
            if (cemcbt <= 0 || nrocbt <= 0)
                throw new ArgumentException("Los datos de la orden de servicio son inválidos");

            return await _repository.MarcarComoTerminadoAsync(cemcbt, nrocbt);
        }
    }
}
