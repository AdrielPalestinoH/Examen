using Data.Repositories;
using Entitys.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class TiendaService : ITiendaService
    {
        private readonly ITiendaRepository _tiendaRepository;

        public TiendaService(ITiendaRepository tiendaRepository)
        {
            _tiendaRepository = tiendaRepository;
        }

        public IEnumerable<Tienda> GetAll() => _tiendaRepository.GetAll();

        public Tienda GetById(int id) => _tiendaRepository.GetById(id);

        public void Add(Tienda tienda) => _tiendaRepository.Add(tienda);

        public void Update(Tienda tienda) => _tiendaRepository.Update(tienda);

        public void Delete(int id) => _tiendaRepository.Delete(id);
    }
}
