using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitys.Modelos
{
    public class ArticuloTienda
    {
        public int ArticuloTiendaId { get; set; }


        [Column("id_articulo")]
        public int ArticuloId { get; set; }
        public Articulo Articulo { get; set; }

        [Column("id_tienda")]
        public int TiendaId { get; set; }
        public Tienda Tienda { get; set; }

        public DateTime FechaRegistro { get; set; }
    }

}
