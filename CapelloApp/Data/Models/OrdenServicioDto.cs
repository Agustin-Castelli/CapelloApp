using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Data.Models
{
    public class OrdenServicioDto
    {
        public string Dominio { get; set; } = string.Empty;
        public string NumeroSerie { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public int Cemcbt { get; set; }
        public int Nrocbt { get; set; }
        public string ServicioTerminado { get; set; } = "N";
    }
}
