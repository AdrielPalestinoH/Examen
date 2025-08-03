using Data.Repositories;
using Entitys.Modelos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class VentaService : IVentaService
    {
        private readonly IVentaRepository _ventaRepo;
        private readonly IStockTiendaRepository _stockRepo;

        public VentaService(IVentaRepository ventaRepo, IStockTiendaRepository stockRepo)
        {
            _ventaRepo = ventaRepo;
            _stockRepo = stockRepo;
        }

        public async Task<int> RealizarVentaAsync(Venta venta)
        {
            // 1. Registrar la Venta y Detalles
            await _ventaRepo.AddAsync(venta);
            await _ventaRepo.SaveChangesAsync();

            // 2. Descontar el Stock de cada artículo vendido en la tienda correspondiente
            foreach (var detalle in venta.Detalles)
            {
                var stock = await _stockRepo.GetByArticuloAndTiendaAsync(detalle.IdArticulo, venta.IdTienda);

                if (stock != null)
                {
                    stock.Stock -= detalle.Cantidad;

                    if (stock.Stock < 0)
                        stock.Stock = 0; // Nunca negativo

                    stock.FechaActualizacion = DateTime.Now;

                    await _stockRepo.UpdateAsync(stock);
                }
            }

            await _stockRepo.SaveChangesAsync();

            return venta.IdVenta;
        }
    }

}
