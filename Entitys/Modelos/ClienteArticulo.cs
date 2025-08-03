using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitys.Modelos
{

    public class ClienteArticulo
    {
        public int ClienteArticuloId { get; set; }

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        public int ArticuloId { get; set; }
        public Articulo Articulo { get; set; }

        public DateTime FechaCompra { get; set; }
        public int Cantidad { get; set; }
    }
}
