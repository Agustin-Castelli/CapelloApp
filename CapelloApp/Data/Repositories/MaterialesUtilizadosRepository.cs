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
    public class MaterialesUtilizadosRepository : IMaterialesUtilizadosRepository
    {
        private readonly string _connectionString;

        public MaterialesUtilizadosRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<MaterialUtilizadoDto>> GetByOrdenAsync(int cemcbt, int nrocbt)
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
            SELECT 
                m.cemcbt AS Cemcbt,
                m.nrocbt AS Nrocbt,
                m.secuencia AS Secuencia,
                m.numeroSerie AS NumeroSerie,
                m.variableCodArt AS VariableCodArt,
                d.descripArt AS DescripcionArticulo,
                m.variableCanArt AS VariableCanArt,
                m.nroPresupuesto AS NroPresupuesto,
                m.estadoPresupuesto AS EstadoPresupuesto
            FROM MaterialesUtilizados m
            LEFT JOIN DescripcionMatUtiliz d ON m.variableCodArt = d.variableCodArt
            WHERE m.cemcbt = @Cemcbt AND m.nrocbt = @Nrocbt
            ORDER BY m.secuencia";

            return await connection.QueryAsync<MaterialUtilizadoDto>(
                query,
                new { Cemcbt = cemcbt, Nrocbt = nrocbt }
            );
        }

        public async Task<MaterialUtilizadoDto?> GetByIdAsync(int cemcbt, int nrocbt, int secuencia)
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
            SELECT 
                m.cemcbt AS Cemcbt,
                m.nrocbt AS Nrocbt,
                m.secuencia AS Secuencia,
                m.numeroSerie AS NumeroSerie,
                m.variableCodArt AS VariableCodArt,
                d.descripArt AS DescripcionArticulo,
                m.variableCanArt AS VariableCanArt,
                m.nroPresupuesto AS NroPresupuesto,
                m.estadoPresupuesto AS EstadoPresupuesto
            FROM MaterialesUtilizados m
            LEFT JOIN DescripcionMatUtiliz d ON m.variableCodArt = d.variableCodArt
            WHERE m.cemcbt = @Cemcbt AND m.nrocbt = @Nrocbt AND m.secuencia = @Secuencia";

            return await connection.QueryFirstOrDefaultAsync<MaterialUtilizadoDto>(
                query,
                new { Cemcbt = cemcbt, Nrocbt = nrocbt, Secuencia = secuencia }
            );
        }

        public async Task<int> CreateAsync(MaterialUtilizadoCreateDto dto)
        {
            using var connection = new SqlConnection(_connectionString);

            // 1. Obtener la próxima secuencia
            var getSecuenciaQuery = @"
            SELECT ISNULL(MAX(secuencia), 0) + 1 
            FROM MaterialesUtilizados 
            WHERE cemcbt = @Cemcbt AND nrocbt = @Nrocbt";

            var nuevaSecuencia = await connection.ExecuteScalarAsync<int>(
                getSecuenciaQuery,
                new { dto.Cemcbt, dto.Nrocbt }
            );

            // 2. Insertar el registro
            var insertQuery = @"
            INSERT INTO MaterialesUtilizados 
                (cemcbt, nrocbt, secuencia, numeroSerie, variableCodArt, variableCanArt, 
                 nroPresupuesto, estadoPresupuesto)
            VALUES 
                (@Cemcbt, @Nrocbt, @Secuencia, @NumeroSerie, @VariableCodArt, @VariableCanArt,
                 @NroPresupuesto, @EstadoPresupuesto)";

            await connection.ExecuteAsync(insertQuery, new
            {
                dto.Cemcbt,
                dto.Nrocbt,
                Secuencia = nuevaSecuencia,
                dto.NumeroSerie,
                dto.VariableCodArt,
                dto.VariableCanArt,
                dto.NroPresupuesto,
                dto.EstadoPresupuesto
            });

            return nuevaSecuencia;
        }

        public async Task<bool> UpdateAsync(MaterialUtilizadoUpdateDto dto)
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
            UPDATE MaterialesUtilizados 
            SET numeroSerie = @NumeroSerie,
                variableCodArt = @VariableCodArt,
                variableCanArt = @VariableCanArt,
                nroPresupuesto = @NroPresupuesto,
                estadoPresupuesto = @EstadoPresupuesto
            WHERE cemcbt = @Cemcbt AND nrocbt = @Nrocbt AND secuencia = @Secuencia";

            var rowsAffected = await connection.ExecuteAsync(query, dto);
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int cemcbt, int nrocbt, int secuencia)
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
            DELETE FROM MaterialesUtilizados 
            WHERE cemcbt = @Cemcbt AND nrocbt = @Nrocbt AND secuencia = @Secuencia";

            var rowsAffected = await connection.ExecuteAsync(
                query,
                new { Cemcbt = cemcbt, Nrocbt = nrocbt, Secuencia = secuencia }
            );

            return rowsAffected > 0;
        }

        public async Task<IEnumerable<DescripcionMatUtiliz>> GetAllArticulosAsync()
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
            SELECT 
                variableCodArt AS VariableCodArt,
                descripArt AS DescripArt
            FROM DescripcionMatUtiliz
            ORDER BY descripArt";

            return await connection.QueryAsync<DescripcionMatUtiliz>(query);
        }
    }
}
