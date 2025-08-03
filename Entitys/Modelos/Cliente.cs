using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitys.Modelos
{
    public class Cliente
    {

        [Column("id_cliente")]
        public int IdCliente { get; set; }
        public string Nombre { get; set; }

        [Column("apellido_paterno")]
        public string ApellidoPaterno { get; set; }
        [Column("apellido_materno")]
        public string ApellidoMaterno { get; set; }
        public string Calle { get; set; }

        [Column("numero_exterior")]
        public string NumeroExterior { get; set; }
        [Column("numero_interior")]
        public string NumeroInterior { get; set; }
        public string Colonia { get; set; }
        public string Municipio { get; set; }
        public string Estado { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Tipo { get; set; }

        public ICollection<ClienteArticulo> ClienteArticulos { get; set; }
    }
}
