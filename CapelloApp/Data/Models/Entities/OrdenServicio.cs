using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Data.Models.Entities
{
    public class OrdenServicio
    {
        public string NumeroSerie { get; set; } = string.Empty;
        public string? ModeloEquipo { get; set; }
        public string? Vehiculo { get; set; }
        public string? ModeloCompresor { get; set; }
        public string? NumSerieCompresor { get; set; }
        public string? ModeloMotor { get; set; }
        public string? NumSerieMotor { get; set; }
        public int? TipoServicio { get; set; }
        public int Cemcbt { get; set; }
        public int Nrocbt { get; set; }
        public string ServicioTerminado { get; set; } = "N";
    }
}
