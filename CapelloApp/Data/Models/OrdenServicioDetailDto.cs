using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Data.Models
{
    public class OrdenServicioDetailDto
    {
        // PKs
        public int Cemcbt { get; set; }
        public int Nrocbt { get; set; }

        // Datos de Unidad
        public string NumeroSerie { get; set; } = string.Empty;
        public string Dominio { get; set; } = string.Empty;
        public int IdCliente { get; set; }
        public string ClienteNombre { get; set; } = string.Empty; // Para mostrar en el form

        // Datos de OrdenServicio
        public string? ModeloEquipo { get; set; }
        public string? Vehiculo { get; set; }
        public string? ModeloCompresor { get; set; }
        public string? NumSerieCompresor { get; set; }
        public string? ModeloMotor { get; set; }
        public string? NumSerieMotor { get; set; }
        public int? TipoServicio { get; set; }
        public string ServicioTerminado { get; set; } = "N";
    }
}
