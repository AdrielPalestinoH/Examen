using Data.Context;
using Entitys.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public class TiendaRepository : ITiendaRepository
    {
        private readonly AppDbContext _context;

        public TiendaRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Tienda> GetAll() => _context.Tiendas.ToList();

        public Tienda GetById(int id) => _context.Tiendas.Find(id);

        public void Add(Tienda tienda)
        {
            _context.Tiendas.Add(tienda);
            _context.SaveChanges();
        }

        public void Update(Tienda tienda)
        {
            _context.Tiendas.Update(tienda);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var tienda = _context.Tiendas.Find(id);
            if (tienda != null)
            {
                _context.Tiendas.Remove(tienda);
                _context.SaveChanges();
            }
        }

    }
}
