using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Data.Models
{
    public class MasDatosCreateUpdateDto
    {
        public int Cemcbt { get; set; }
        public int Nrocbt { get; set; }
        public string NumeroSerie { get; set; } = string.Empty;
        public int? Hormec { get; set; }
        public int? Horelect { get; set; }
        public string? Carroc { get; set; }
        public string? Ref { get; set; }
        public int? Canrefrig { get; set; }
        public int? Voltaje { get; set; }
        public string? MACHMI { get; set; }
        public string? ControlHPM { get; set; }
        public string? LPM { get; set; }
        public string? CMGME { get; set; }
        public string? BLUEBOX { get; set; }
        public DateTime? VariableIN { get; set; }
        public DateTime? VariableOUT { get; set; }
    }
}
