using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Data.Models.Entities
{
    public class ServicioRealizado
    {
        public string NumeroSerie { get; set; } = string.Empty;
        public int? CantHorasServ { get; set; }
        public string? ServRealiz { get; set; }
        public int Cemcbt { get; set; }
        public int Nrocbt { get; set; }
    }
}
