using CapelloApp.Data.Interfaces;
using CapelloApp.Data.Models;
using CapelloApp.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private string? _usuarioActual;

        public AuthService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public string? UsuarioActual => _usuarioActual;

        public bool EstaAutenticado => !string.IsNullOrEmpty(_usuarioActual);

        public async Task<bool> LoginAsync(LoginDto loginDto)
        {
            if (string.IsNullOrWhiteSpace(loginDto.Usuario) || string.IsNullOrWhiteSpace(loginDto.Contraseña))
            {
                return false;
            }

            var usuario = await _usuarioRepository.ValidarCredencialesAsync(loginDto.Usuario, loginDto.Contraseña);

            if (usuario != null)
            {
                _usuarioActual = usuario.Nomusr;
                return true;
            }

            return false;
        }

        public void Logout()
        {
            _usuarioActual = null;
        }
    }
}
