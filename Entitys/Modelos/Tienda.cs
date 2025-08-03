using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitys.Modelos
{
    public class Tienda
    {
        [Column("id_tienda")]
        public int TiendaId { get; set; }

        [Column("nombre_sucursal")]
        public string Sucursal { get; set; }
        public string Calle { get; set; }

        [Column("numero_exterior")]
        public string NumeroExterior { get; set; }

        [Column("numero_interior")]
        public string NumeroInterior { get; set; }
        public string Colonia { get; set; }
        public string Municipio { get; set; }
        public string Estado { get; set; }
        public string Telefono { get; set; }

        [Column("codigo_postal")]
        public string CodigoPostal { get; set; }
         
    }
}
