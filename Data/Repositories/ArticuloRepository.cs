using Data.Context;
using Entitys.Modelos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public class ArticuloRepository : IArticuloRepository
    {
        private readonly AppDbContext _context;

        public ArticuloRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Articulo> GetAll()
        {
            return _context.Articulos.ToList();
        }

        public Articulo GetById(int id)
        {
            return _context.Articulos.FirstOrDefault();
        }

        public void Add(Articulo articulo)
        {
            _context.Articulos.Add(articulo);
            _context.SaveChanges();
        }

        public void Update(Articulo articulo)
        {
            _context.Articulos.Update(articulo);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var articulo = _context.Articulos.Find(id);
            if (articulo != null)
            {
                _context.Articulos.Remove(articulo);
                _context.SaveChanges();
            }
        }


        public async Task<List<Articulo>> GetArticulosByTienda(int idTienda)
        {
            return await _context.Stock_Tienda
                .Include(s => s.Articulo)
                .Where(s => s.IdTienda == idTienda)
                .Select(s => s.Articulo)
                .ToListAsync();
        }
    }
}
