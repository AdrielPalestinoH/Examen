using Data.Context;
using Entitys.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories
{
    public class StockTiendaRepository : IStockTiendaRepository
    {
        private readonly AppDbContext _context;

        public StockTiendaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<StockTienda?> GetByArticuloAndTiendaAsync(int idArticulo, int idTienda)
        {
            return await _context.Stock_Tienda
                .FirstOrDefaultAsync(st => st.IdArticulo == idArticulo && st.IdTienda == idTienda);
        }

        public Task UpdateAsync(StockTienda stock)
        {
            _context.Stock_Tienda.Update(stock);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        // IMPLEMENTACIONES EXTRA (Por si luego las necesitas):

        public async Task<List<StockTienda>> GetAllAsync()
        {
            return await _context.Stock_Tienda.ToListAsync();
        }

        public async Task<StockTienda?> GetByIdAsync(int id)
        {
            return await _context.Stock_Tienda.FindAsync(id);
        }

        public async Task AddAsync(StockTienda stockTienda)
        {
            await _context.Stock_Tienda.AddAsync(stockTienda);
        }

        public async Task DeleteAsync(int id)
        {
            var stock = await _context.Stock_Tienda.FindAsync(id);
            if (stock != null)
            {
                _context.Stock_Tienda.Remove(stock);
            }
        }
    }
}
