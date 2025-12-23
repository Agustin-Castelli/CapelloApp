using CapelloApp.Data.Interfaces;
using CapelloApp.Data.Models;
using CapelloApp.Data.Models.Entities;
using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Data.Repositories
{
    public class OrdenServicioRepository : IOrdenServicioRepository
    {
        private readonly string _connectionString;

        public OrdenServicioRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<OrdenServicioDto>> GetAllServiciosTecnicosAsync()
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
        SELECT 
            u.dominio AS Dominio,
            u.numeroSerie AS NumeroSerie,
            c.nombre AS Cliente,
            u.cemcbt AS Cemcbt,
            u.nrocbt AS Nrocbt,
            os.servicioTerminado AS ServicioTerminado
        FROM unidades u
        INNER JOIN OrdenServicio os ON u.cemcbt = os.cemcbt AND u.nrocbt = os.nrocbt
        LEFT JOIN clientes c ON CAST(u.cliente AS INT) = c.idCliente
        WHERE os.servicioTerminado = 'N'
        ORDER BY u.nrocbt DESC";

            return await connection.QueryAsync<OrdenServicioDto>(query);
        }

        public async Task<OrdenServicioDetailDto?> GetByIdAsync(int cemcbt, int nrocbt)
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
            SELECT 
                os.cemcbt AS Cemcbt,
                os.nrocbt AS Nrocbt,
                os.numeroSerie AS NumeroSerie,
                u.dominio AS Dominio,
                CAST(u.cliente AS INT) AS IdCliente,
                c.nombre AS ClienteNombre,
                os.modeloEquipo AS ModeloEquipo,
                os.vehiculo AS Vehiculo,
                os.modeloCompresor AS ModeloCompresor,
                os.numSerieCompresor AS NumSerieCompresor,
                os.modeloMotor AS ModeloMotor,
                os.numSerieMotor AS NumSerieMotor,
                os.TipoServicio AS TipoServicio,
                os.servicioTerminado AS ServicioTerminado
            FROM OrdenServicio os
            INNER JOIN unidades u ON os.cemcbt = u.cemcbt AND os.nrocbt = u.nrocbt
            LEFT JOIN clientes c ON CAST(u.cliente AS INT) = c.idCliente
            WHERE os.cemcbt = @Cemcbt AND os.nrocbt = @Nrocbt";

            return await connection.QueryFirstOrDefaultAsync<OrdenServicioDetailDto>(
                query,
                new { Cemcbt = cemcbt, Nrocbt = nrocbt }
            );
        }

        public async Task<int> CreateAsync(OrdenServicioCreateDto dto)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                // 1. Obtener el próximo nrocbt
                var getNrocbtQuery = "SELECT ISNULL(MAX(nrocbt), 1000) + 1 FROM OrdenServicio WHERE cemcbt = @Cemcbt";
                var nuevoNrocbt = await connection.ExecuteScalarAsync<int>(getNrocbtQuery, new { dto.Cemcbt }, transaction);

                // 2. Insertar en OrdenServicio
                var insertOrdenQuery = @"
                INSERT INTO OrdenServicio 
                    (numeroSerie, modeloEquipo, vehiculo, modeloCompresor, numSerieCompresor, 
                     modeloMotor, numSerieMotor, TipoServicio, cemcbt, nrocbt, servicioTerminado)
                VALUES 
                    (@NumeroSerie, @ModeloEquipo, @Vehiculo, @ModeloCompresor, @NumSerieCompresor,
                     @ModeloMotor, @NumSerieMotor, @TipoServicio, @Cemcbt, @Nrocbt, @ServicioTerminado)";

                await connection.ExecuteAsync(insertOrdenQuery, new
                {
                    dto.NumeroSerie,
                    dto.ModeloEquipo,
                    dto.Vehiculo,
                    dto.ModeloCompresor,
                    dto.NumSerieCompresor,
                    dto.ModeloMotor,
                    dto.NumSerieMotor,
                    dto.TipoServicio,
                    dto.Cemcbt,
                    Nrocbt = nuevoNrocbt,
                    dto.ServicioTerminado
                }, transaction);

                // 3. Insertar en Unidades
                var insertUnidadQuery = @"
                INSERT INTO unidades (numeroSerie, dominio, cliente, cemcbt, nrocbt)
                VALUES (@NumeroSerie, @Dominio, @Cliente, @Cemcbt, @Nrocbt)";

                await connection.ExecuteAsync(insertUnidadQuery, new
                {
                    dto.NumeroSerie,
                    dto.Dominio,
                    Cliente = dto.IdCliente.ToString(),
                    dto.Cemcbt,
                    Nrocbt = nuevoNrocbt
                }, transaction);

                transaction.Commit();
                return nuevoNrocbt;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<bool> UpdateAsync(OrdenServicioUpdateDto dto)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                // 1. Actualizar OrdenServicio
                var updateOrdenQuery = @"
                UPDATE OrdenServicio 
                SET numeroSerie = @NumeroSerie,
                    modeloEquipo = @ModeloEquipo,
                    vehiculo = @Vehiculo,
                    modeloCompresor = @ModeloCompresor,
                    numSerieCompresor = @NumSerieCompresor,
                    modeloMotor = @ModeloMotor,
                    numSerieMotor = @NumSerieMotor,
                    TipoServicio = @TipoServicio,
                    servicioTerminado = @ServicioTerminado
                WHERE cemcbt = @Cemcbt AND nrocbt = @Nrocbt";

                var rowsAffected = await connection.ExecuteAsync(updateOrdenQuery, dto, transaction);

                if (rowsAffected == 0)
                {
                    transaction.Rollback();
                    return false;
                }

                // 2. Actualizar Unidades
                var updateUnidadQuery = @"
                UPDATE unidades 
                SET numeroSerie = @NumeroSerie,
                    dominio = @Dominio,
                    cliente = @Cliente
                WHERE cemcbt = @Cemcbt AND nrocbt = @Nrocbt";

                await connection.ExecuteAsync(updateUnidadQuery, new
                {
                    dto.NumeroSerie,
                    dto.Dominio,
                    Cliente = dto.IdCliente.ToString(),
                    dto.Cemcbt,
                    dto.Nrocbt
                }, transaction);

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<IEnumerable<Cliente>> GetAllClientesAsync()
        {
            using var connection = new SqlConnection(_connectionString);

            var query = "SELECT idCliente AS IdCliente, nombre AS Nombre, direccion AS Direccion, contacto AS Contacto FROM clientes ORDER BY nombre";

            return await connection.QueryAsync<Cliente>(query);
        }

        public async Task<IEnumerable<OrdenServicioDto>> GetServiciosAnterioresAsync()
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
        SELECT 
            u.dominio AS Dominio,
            u.numeroSerie AS NumeroSerie,
            c.nombre AS Cliente,
            u.cemcbt AS Cemcbt,
            u.nrocbt AS Nrocbt,
            os.servicioTerminado AS ServicioTerminado
        FROM unidades u
        INNER JOIN OrdenServicio os ON u.cemcbt = os.cemcbt AND u.nrocbt = os.nrocbt
        LEFT JOIN clientes c ON CAST(u.cliente AS INT) = c.idCliente
        WHERE os.servicioTerminado = 'S'
        ORDER BY u.nrocbt DESC";

            return await connection.QueryAsync<OrdenServicioDto>(query);
        }

        public async Task<bool> MarcarComoTerminadoAsync(int cemcbt, int nrocbt)
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
        UPDATE OrdenServicio 
        SET servicioTerminado = 'S'
        WHERE cemcbt = @Cemcbt AND nrocbt = @Nrocbt";

            var rowsAffected = await connection.ExecuteAsync(
                query,
                new { Cemcbt = cemcbt, Nrocbt = nrocbt }
            );

            return rowsAffected > 0;
        }
    }
}
