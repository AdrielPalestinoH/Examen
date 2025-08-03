using Data.Repositories;
using Entitys.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class ArticuloService : IArticuloService
    {
        private readonly IArticuloRepository _articuloRepository;

        public ArticuloService(IArticuloRepository articuloRepository)
        {
            _articuloRepository = articuloRepository;
        }

        public async Task<List<Articulo>> GetArticulosByTienda(int idTienda)
        {
            return await _articuloRepository.GetArticulosByTienda(idTienda);
        }

       

        public IEnumerable<Articulo> GetAll()
        {
            return _articuloRepository.GetAll();
        }

        public Articulo GetById(int id)
        {
            return _articuloRepository.GetById(id);
        }

        public void Add(Articulo articulo)
        {
            _articuloRepository.Add(articulo);
        }

        public void Update(Articulo articulo)
        {
            _articuloRepository.Update(articulo);
        }

        public void Delete(int id)
        {
            _articuloRepository.Delete(id);
        }
    }
}
