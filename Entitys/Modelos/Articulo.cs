using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitys.Modelos
{
    public class Articulo
    {
        [Column("id_articulo")]
        public int ArticuloId { get; set; }
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }

        [Column("imagen_url")]
        public string ImagenUrl { get; set; }
        public string Categoria { get; set; }
        public string Marca { get; set; }
      

    }
}
