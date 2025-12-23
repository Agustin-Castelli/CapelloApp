using CapelloApp.Data.Interfaces;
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
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly string _connectionString;

        public UsuarioRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<Usuario?> ValidarCredencialesAsync(string usuario, string contraseña)
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
            SELECT 
                codusr AS Codusr,
                nomusr AS Nomusr,
                pwdusr AS Pwdusr,
                inactivo AS Inactivo
            FROM sisusuar
            WHERE RTRIM(nomusr) = @Usuario 
              AND RTRIM(pwdusr) = @Contraseña
              AND (inactivo IS NULL OR inactivo = 0)";

            return await connection.QueryFirstOrDefaultAsync<Usuario>(
                query,
                new { Usuario = usuario.Trim(), Contraseña = contraseña.Trim() }
            );
        }
    }
}
