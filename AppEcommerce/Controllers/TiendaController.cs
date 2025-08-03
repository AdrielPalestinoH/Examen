using Business.Services;
using Entitys.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppEcommerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TiendaController : ControllerBase
    {
        private readonly ITiendaService _tiendaService;

        public TiendaController(ITiendaService tiendaService)
        {
            _tiendaService = tiendaService;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_tiendaService.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var tienda = _tiendaService.GetById(id);
            if (tienda == null) return NotFound();
            return Ok(tienda);
        }

        [HttpPost]
        public IActionResult Add([FromBody] Tienda tienda)
        {
            _tiendaService.Add(tienda);
            return Ok("Tienda creada correctamente");
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Tienda tienda)
        {
            if (id != tienda.TiendaId) return BadRequest("ID mismatch");
            _tiendaService.Update(tienda);
            return Ok("Tienda actualizada correctamente");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _tiendaService.Delete(id);
            return Ok("Tienda eliminada correctamente");
        }
    }
}
