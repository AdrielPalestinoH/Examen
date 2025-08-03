using Entitys.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public interface IVentaRepository
    {
        Task AddAsync(Venta venta);
        Task SaveChangesAsync();
    }
}
