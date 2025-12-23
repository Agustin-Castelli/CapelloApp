using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Data.Models
{
    public class MaterialUtilizadoDto
    {
        public int Cemcbt { get; set; }
        public int Nrocbt { get; set; }
        public int Secuencia { get; set; }
        public string? NumeroSerie { get; set; }
        public string? VariableCodArt { get; set; }
        public string? DescripcionArticulo { get; set; } // JOIN con DescripcionMatUtiliz
        public int? VariableCanArt { get; set; }
        public int? NroPresupuesto { get; set; }
        public string? EstadoPresupuesto { get; set; }
    }
}
