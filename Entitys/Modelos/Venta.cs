using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitys.Modelos
{
    public class Venta
    {

        [Key]
        public int IdVenta { get; set; }
        public int IdCliente { get; set; }
        public int IdTienda { get; set; }
        public DateTime FechaVenta { get; set; }
        public decimal Total { get; set; }

        public Cliente Cliente { get; set; }
        public Tienda Tienda { get; set; }
        public List<VentaDetalle> Detalles { get; set; }
    }
}
