using CapelloApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Services.Interfaces
{
    public interface IAuthService
    {
        Task<bool> LoginAsync(LoginDto loginDto);
        string? UsuarioActual { get; }
        bool EstaAutenticado { get; }
        void Logout();
    }
}
