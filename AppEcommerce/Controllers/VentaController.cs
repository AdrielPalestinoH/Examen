using Business.Services;
using Entitys.DTOs;
using Entitys.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppEcommerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VentaController : ControllerBase
    {
        private readonly IVentaService _ventaService;

        public VentaController(IVentaService ventaService)
        {
            _ventaService = ventaService;
        }


        [HttpPost]
        [Route("checkout")]
        [Authorize]
        public async Task<IActionResult> Checkout([FromBody] VentaRequestDTO dto)
        {
            var venta = new Venta
            {
                IdCliente = dto.IdCliente,
                IdTienda = dto.IdTienda,
                FechaVenta = DateTime.Now,
                Total = dto.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario),
                Detalles = dto.Detalles.Select(d => new VentaDetalle
                {
                    IdArticulo = d.IdArticulo,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario
                }).ToList()
            };

            var ventaId = await _ventaService.RealizarVentaAsync(venta);

            return Ok(new { Message = "Compra realizada con éxito", VentaId = ventaId });
        }
    }
}
