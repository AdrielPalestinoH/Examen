using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    using Entitys.Modelos;

    public interface IStockTiendaRepository
    {
        Task<List<StockTienda>> GetAllAsync();
        Task<StockTienda> GetByIdAsync(int id);
        Task AddAsync(StockTienda stockTienda);
        Task UpdateAsync(StockTienda stockTienda);
        Task DeleteAsync(int id);

        Task<StockTienda?> GetByArticuloAndTiendaAsync(int idArticulo, int idTienda);
        
        Task SaveChangesAsync();
    }

}
