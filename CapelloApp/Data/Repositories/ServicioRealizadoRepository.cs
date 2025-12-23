using CapelloApp.Data.Interfaces;
using CapelloApp.Data.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Data.Repositories
{
    public class ServicioRealizadoRepository : IServicioRealizadoRepository
    {
        private readonly string _connectionString;

        public ServicioRealizadoRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<ServicioRealizadoDto?> GetByIdAsync(int cemcbt, int nrocbt)
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
            SELECT 
                cemcbt AS Cemcbt,
                nrocbt AS Nrocbt,
                numeroSerie AS NumeroSerie,
                cantHorasServ AS CantHorasServ,
                servRealiz AS ServRealiz
            FROM ServicioRealizado
            WHERE cemcbt = @Cemcbt AND nrocbt = @Nrocbt";

            return await connection.QueryFirstOrDefaultAsync<ServicioRealizadoDto>(
                query,
                new { Cemcbt = cemcbt, Nrocbt = nrocbt }
            );
        }

        public async Task<bool> ExistsAsync(int cemcbt, int nrocbt)
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
            SELECT COUNT(1) 
            FROM ServicioRealizado 
            WHERE cemcbt = @Cemcbt AND nrocbt = @Nrocbt";

            var count = await connection.ExecuteScalarAsync<int>(
                query,
                new { Cemcbt = cemcbt, Nrocbt = nrocbt }
            );

            return count > 0;
        }

        public async Task<bool> CreateAsync(ServicioRealizadoDto dto)
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
            INSERT INTO ServicioRealizado 
                (cemcbt, nrocbt, numeroSerie, cantHorasServ, servRealiz)
            VALUES 
                (@Cemcbt, @Nrocbt, @NumeroSerie, @CantHorasServ, @ServRealiz)";

            var rowsAffected = await connection.ExecuteAsync(query, dto);
            return rowsAffected > 0;
        }

        public async Task<bool> UpdateAsync(ServicioRealizadoDto dto)
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
            UPDATE ServicioRealizado 
            SET numeroSerie = @NumeroSerie,
                cantHorasServ = @CantHorasServ,
                servRealiz = @ServRealiz
            WHERE cemcbt = @Cemcbt AND nrocbt = @Nrocbt";

            var rowsAffected = await connection.ExecuteAsync(query, dto);
            return rowsAffected > 0;
        }
    }
}
