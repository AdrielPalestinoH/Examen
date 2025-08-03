using Entitys.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public interface IArticuloService
    {
        IEnumerable<Articulo> GetAll();
        Articulo GetById(int id);
        void Add(Articulo articulo);
        void Update(Articulo articulo);
        void Delete(int id);
        Task<List<Articulo>> GetArticulosByTienda(int idTienda);


    }
}
