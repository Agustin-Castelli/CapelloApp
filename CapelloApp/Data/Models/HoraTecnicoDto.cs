using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Data.Models
{
    public class HoraTecnicoDto
    {
        public int Cemcbt { get; set; }
        public int Nrocbt { get; set; }
        public int Secuencia { get; set; }
        public string? NumeroSerie { get; set; }
        public int? HsTecnico { get; set; }
        public string? NomTecnico { get; set; }
    }
}
