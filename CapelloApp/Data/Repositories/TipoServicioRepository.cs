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
    public class TiposDeServicioRepository : ITiposDeServicioRepository
    {
        private readonly string _connectionString;

        public TiposDeServicioRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<TipoServicioDto>> GetAllAsync()
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
            SELECT 
                tipoServicio AS TipoServ,
                tipoServDescrip AS TipoServDescrip
            FROM TiposDeServicio
            ORDER BY tipoServDescrip";

            return await connection.QueryAsync<TipoServicioDto>(query);
        }
    }
}
