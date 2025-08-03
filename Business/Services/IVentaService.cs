using Entitys.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public interface IVentaService
    {
        Task<int> RealizarVentaAsync(Venta venta);

    }

}
