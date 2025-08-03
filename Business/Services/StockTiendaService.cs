using Data.Repositories;
using Entitys.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class StockTiendaService : IStockTiendaService
    {
        private readonly IStockTiendaRepository _stockRepo;

        public StockTiendaService(IStockTiendaRepository stockRepo)
        {
            _stockRepo = stockRepo;
        }

        public Task<List<StockTienda>> GetAllAsync() => _stockRepo.GetAllAsync();
        public Task<StockTienda> GetByIdAsync(int id) => _stockRepo.GetByIdAsync(id);
        public Task AddAsync(StockTienda stockTienda) => _stockRepo.AddAsync(stockTienda);
        public Task UpdateAsync(StockTienda stockTienda) => _stockRepo.UpdateAsync(stockTienda);
        public Task DeleteAsync(int id) => _stockRepo.DeleteAsync(id);

        public async Task<StockTienda?> GetByArticuloAndTiendaAsync(int idArticulo, int idTienda)
        {
            return (await _stockRepo.GetAllAsync())
                  .FirstOrDefault(s => s.IdArticulo == idArticulo && s.IdTienda == idTienda);
        }
    }
}
