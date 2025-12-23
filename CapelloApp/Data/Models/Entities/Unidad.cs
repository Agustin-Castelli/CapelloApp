using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Data.Models.Entities
{
    public class Unidad
    {
        public string NumeroSerie { get; set; } = string.Empty;
        public string? Dominio { get; set; }
        public string? Cliente { get; set; }
        public int Cemcbt { get; set; }
        public int Nrocbt { get; set; }
    }
}
