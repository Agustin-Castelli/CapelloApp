using CapelloApp.Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Data.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> ValidarCredencialesAsync(string usuario, string contraseña);
    }
}
