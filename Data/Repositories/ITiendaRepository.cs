using Entitys.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public interface ITiendaRepository
    {
        IEnumerable<Tienda> GetAll();
        Tienda GetById(int id);
        void Add(Tienda tienda);
        void Update(Tienda tienda);
        void Delete(int id);
    }
}
