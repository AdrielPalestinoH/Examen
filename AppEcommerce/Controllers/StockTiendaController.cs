using Business.Services;
using Entitys.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppEcommerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StockTiendaController : ControllerBase
    {
        private readonly IStockTiendaService _stockService;

        public StockTiendaController(IStockTiendaService stockService)
        {
            _stockService = stockService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var stocks = await _stockService.GetAllAsync();
            return Ok(stocks);
        }
        //[HttpPost]
        //public async Task<IActionResult> Add([FromBody] StockTienda stock)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //    stock.FechaActualizacion = DateTime.Now;
        //    await _stockService.AddAsync(stock);
        //    return Ok();
        //}

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] StockTienda stock)
        {
            if (id != stock.IdStock)
                return BadRequest("ID mismatch");

            await _stockService.UpdateAsync(stock);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _stockService.DeleteAsync(id);
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> AddOrUpdate([FromBody] StockTienda stock)
        {
            var existing = await _stockService.GetByArticuloAndTiendaAsync(stock.IdArticulo, stock.IdTienda);

            if (existing != null)
            {
                // Actualiza si ya existe
                existing.Stock = stock.Stock;
                existing.FechaActualizacion = DateTime.Now;
                await _stockService.UpdateAsync(existing);
            }
            else
            {
                // Agrega si no existe
                stock.FechaActualizacion = DateTime.Now;
                await _stockService.AddAsync(stock);
            }

            return Ok();
        }

    }
}
