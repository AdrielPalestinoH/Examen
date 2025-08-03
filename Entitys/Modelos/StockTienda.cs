using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitys.Modelos
{
    public class StockTienda
    {


        [Column("id_stock")]
        public int IdStock { get; set; }


        [Column("id_articulo")]
        public int IdArticulo { get; set; }


        [Column("id_tienda")]
        public int IdTienda { get; set; }
        public int Stock { get; set; }


        [Column("fecha_actualizacion")]
        public DateTime? FechaActualizacion { get; set; }



        // Navegación
        public Articulo? Articulo { get; set; }
        public Tienda? Tienda { get; set; }
    }
}
