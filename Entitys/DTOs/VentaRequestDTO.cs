using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitys.DTOs
{
    public class VentaRequestDTO
    {
        public int IdCliente { get; set; }
        public int IdTienda { get; set; }
        public List<VentaDetalleDTO> Detalles { get; set; }
    }
}
