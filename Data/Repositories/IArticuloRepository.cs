using Entitys.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public interface IArticuloRepository
    {
        IEnumerable<Articulo> GetAll();
        Articulo GetById(int id);
        void Add(Articulo articulo);
        void Update(Articulo articulo);
        void Delete(int id);
        Task<List<Articulo>> GetArticulosByTienda(int idTienda);

    }
}
