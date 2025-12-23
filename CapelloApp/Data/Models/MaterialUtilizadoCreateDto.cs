using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Data.Models
{
    public class MaterialUtilizadoCreateDto
    {
        public int Cemcbt { get; set; }
        public int Nrocbt { get; set; }
        public string NumeroSerie { get; set; } = string.Empty;
        public string VariableCodArt { get; set; } = string.Empty;
        public int VariableCanArt { get; set; }
        public int? NroPresupuesto { get; set; }
        public string? EstadoPresupuesto { get; set; }
    }
}
