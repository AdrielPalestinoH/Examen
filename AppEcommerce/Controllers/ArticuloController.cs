using Business.Services;
using Entitys.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppEcommerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArticuloController : ControllerBase
    {
        private readonly IArticuloService _articuloService;

        public ArticuloController(IArticuloService articuloService)
        {
            _articuloService = articuloService;
        }

        [HttpGet]
        [Authorize]
        public IActionResult GetAll()
        {
            var articulos = _articuloService.GetAll();
            return Ok(articulos);
        }

        [HttpGet("{id}")]
        [Authorize]
        public IActionResult GetById(int id)
        {
            var articulo = _articuloService.GetById(id);
            if (articulo == null) return NotFound();
            return Ok(articulo);
        }

        [HttpPost]
        [Authorize]
        public IActionResult Add([FromBody] Articulo articulo)
        {
            _articuloService.Add(articulo);
            return Ok("Artículo agregado correctamente");
        }

        [HttpPut("{id}")]
        [Authorize]
        public IActionResult Update(int id, [FromBody] Articulo articulo)
        {
            var existing = _articuloService.GetById(id);
            if (existing == null) return NotFound();

            articulo.ArticuloId = id;
            _articuloService.Update(articulo);
            return Ok("Artículo actualizado");
        }

        [HttpDelete("{id}")]
        [Authorize]
        public IActionResult Delete(int id)
        {
            var existing = _articuloService.GetById(id);
            if (existing == null) return NotFound();

            _articuloService.Delete(id);
            return Ok("Artículo eliminado");
        }


        [HttpGet("ByTienda/{idTienda}")]
        [Authorize]
        public async Task<IActionResult> GetArticulosByTienda(int idTienda)
        {
            var articulos = await _articuloService.GetArticulosByTienda(idTienda);
            return Ok(articulos);
        }
    }
}
