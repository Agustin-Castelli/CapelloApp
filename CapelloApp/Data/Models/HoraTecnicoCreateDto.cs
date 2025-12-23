using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Data.Models
{
    public class HoraTecnicoCreateDto
    {
        public int Cemcbt { get; set; }
        public int Nrocbt { get; set; }
        public string NumeroSerie { get; set; } = string.Empty;
        public int HsTecnico { get; set; }
        public string NomTecnico { get; set; } = string.Empty;
    }
}
