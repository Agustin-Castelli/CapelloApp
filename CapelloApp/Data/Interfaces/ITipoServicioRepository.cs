using CapelloApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Data.Interfaces
{
    public interface ITiposDeServicioRepository
    {
        Task<IEnumerable<TipoServicioDto>> GetAllAsync();
    }
}
