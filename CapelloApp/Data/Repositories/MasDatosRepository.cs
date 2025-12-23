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
    public class MasDatosRepository : IMasDatosRepository
    {
        private readonly string _connectionString;

        public MasDatosRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<MasDatosDto?> GetByIdAsync(int cemcbt, int nrocbt)
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
            SELECT 
                cemcbt AS Cemcbt,
                nrocbt AS Nrocbt,
                numeroSerie AS NumeroSerie,
                hormec AS Hormec,
                horelect AS Horelect,
                carroc AS Carroc,
                ref AS Ref,
                canrefrig AS Canrefrig,
                voltaje AS Voltaje,
                MACHMI AS MACHMI,
                controlHPM AS ControlHPM,
                LPM AS LPM,
                CMGME AS CMGME,
                BLUEBOX AS BLUEBOX,
                variableIN AS VariableIN,
                variableOUT AS VariableOUT
            FROM MasDatos
            WHERE cemcbt = @Cemcbt AND nrocbt = @Nrocbt";

            return await connection.QueryFirstOrDefaultAsync<MasDatosDto>(
                query,
                new { Cemcbt = cemcbt, Nrocbt = nrocbt }
            );
        }

        public async Task<bool> ExistsAsync(int cemcbt, int nrocbt)
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
            SELECT COUNT(1) 
            FROM MasDatos 
            WHERE cemcbt = @Cemcbt AND nrocbt = @Nrocbt";

            var count = await connection.ExecuteScalarAsync<int>(
                query,
                new { Cemcbt = cemcbt, Nrocbt = nrocbt }
            );

            return count > 0;
        }

        public async Task<bool> CreateAsync(MasDatosCreateUpdateDto dto)
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
            INSERT INTO MasDatos 
                (cemcbt, nrocbt, numeroSerie, hormec, horelect, carroc, ref, canrefrig, 
                 voltaje, MACHMI, controlHPM, LPM, CMGME, BLUEBOX, variableIN, variableOUT)
            VALUES 
                (@Cemcbt, @Nrocbt, @NumeroSerie, @Hormec, @Horelect, @Carroc, @Ref, @Canrefrig,
                 @Voltaje, @MACHMI, @ControlHPM, @LPM, @CMGME, @BLUEBOX, @VariableIN, @VariableOUT)";

            var rowsAffected = await connection.ExecuteAsync(query, dto);
            return rowsAffected > 0;
        }

        public async Task<bool> UpdateAsync(MasDatosCreateUpdateDto dto)
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
            UPDATE MasDatos 
            SET numeroSerie = @NumeroSerie,
                hormec = @Hormec,
                horelect = @Horelect,
                carroc = @Carroc,
                ref = @Ref,
                canrefrig = @Canrefrig,
                voltaje = @Voltaje,
                MACHMI = @MACHMI,
                controlHPM = @ControlHPM,
                LPM = @LPM,
                CMGME = @CMGME,
                BLUEBOX = @BLUEBOX,
                variableIN = @VariableIN,
                variableOUT = @VariableOUT
            WHERE cemcbt = @Cemcbt AND nrocbt = @Nrocbt";

            var rowsAffected = await connection.ExecuteAsync(query, dto);
            return rowsAffected > 0;
        }
    }
}
