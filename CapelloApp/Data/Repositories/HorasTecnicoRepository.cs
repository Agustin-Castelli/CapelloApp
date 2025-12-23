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
    public class HorasTecnicoRepository : IHorasTecnicoRepository
    {
        private readonly string _connectionString;

        public HorasTecnicoRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<HoraTecnicoDto>> GetByOrdenAsync(int cemcbt, int nrocbt)
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
            SELECT 
                cemcbt AS Cemcbt,
                nrocbt AS Nrocbt,
                secuencia AS Secuencia,
                numeroSerie AS NumeroSerie,
                hsTecnico AS HsTecnico,
                nomTecnico AS NomTecnico
            FROM HorasTecnico
            WHERE cemcbt = @Cemcbt AND nrocbt = @Nrocbt
            ORDER BY secuencia";

            return await connection.QueryAsync<HoraTecnicoDto>(
                query,
                new { Cemcbt = cemcbt, Nrocbt = nrocbt }
            );
        }

        public async Task<HoraTecnicoDto?> GetByIdAsync(int cemcbt, int nrocbt, int secuencia)
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
            SELECT 
                cemcbt AS Cemcbt,
                nrocbt AS Nrocbt,
                secuencia AS Secuencia,
                numeroSerie AS NumeroSerie,
                hsTecnico AS HsTecnico,
                nomTecnico AS NomTecnico
            FROM HorasTecnico
            WHERE cemcbt = @Cemcbt AND nrocbt = @Nrocbt AND secuencia = @Secuencia";

            return await connection.QueryFirstOrDefaultAsync<HoraTecnicoDto>(
                query,
                new { Cemcbt = cemcbt, Nrocbt = nrocbt, Secuencia = secuencia }
            );
        }

        public async Task<int> CreateAsync(HoraTecnicoCreateDto dto)
        {
            using var connection = new SqlConnection(_connectionString);

            // Obtener la próxima secuencia
            var getSecuenciaQuery = @"
            SELECT ISNULL(MAX(secuencia), 0) + 1 
            FROM HorasTecnico 
            WHERE cemcbt = @Cemcbt AND nrocbt = @Nrocbt";

            var nuevaSecuencia = await connection.ExecuteScalarAsync<int>(
                getSecuenciaQuery,
                new { dto.Cemcbt, dto.Nrocbt }
            );

            // Insertar el registro
            var insertQuery = @"
            INSERT INTO HorasTecnico 
                (cemcbt, nrocbt, secuencia, numeroSerie, hsTecnico, nomTecnico)
            VALUES 
                (@Cemcbt, @Nrocbt, @Secuencia, @NumeroSerie, @HsTecnico, @NomTecnico)";

            await connection.ExecuteAsync(insertQuery, new
            {
                dto.Cemcbt,
                dto.Nrocbt,
                Secuencia = nuevaSecuencia,
                dto.NumeroSerie,
                dto.HsTecnico,
                dto.NomTecnico
            });

            return nuevaSecuencia;
        }

        public async Task<bool> UpdateAsync(HoraTecnicoUpdateDto dto)
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
            UPDATE HorasTecnico 
            SET numeroSerie = @NumeroSerie,
                hsTecnico = @HsTecnico,
                nomTecnico = @NomTecnico
            WHERE cemcbt = @Cemcbt AND nrocbt = @Nrocbt AND secuencia = @Secuencia";

            var rowsAffected = await connection.ExecuteAsync(query, dto);
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int cemcbt, int nrocbt, int secuencia)
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
            DELETE FROM HorasTecnico 
            WHERE cemcbt = @Cemcbt AND nrocbt = @Nrocbt AND secuencia = @Secuencia";

            var rowsAffected = await connection.ExecuteAsync(
                query,
                new { Cemcbt = cemcbt, Nrocbt = nrocbt, Secuencia = secuencia }
            );

            return rowsAffected > 0;
        }
    }
}
