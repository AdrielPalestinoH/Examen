using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitys.DTOs
{
    public class VentaCreateDTO
    {
        public int IdCliente { get; set; }
        public int IdTienda { get; set; }
        public List<ItemVentaDto> Items { get; set; } = new();
    }

    public class ItemVentaDto
    {
        public int IdArticulo { get; set; }
        public int Cantidad { get; set; }
    }
}
