using Business.Services;
using Entitys.DTOs;
using Entitys.Modelos;
using Microsoft.AspNetCore.Mvc;

namespace AppEcommerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteService _clienteService;
        private readonly IAuthService _authService;

        public ClienteController(IClienteService clienteService, IAuthService authService)
        {
            _clienteService = clienteService;
            _authService = authService;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] ClienteRegisterDto dto)
        {
            var existingCliente = _clienteService.GetClienteByEmail(dto.Email);
            if (existingCliente != null)
                return BadRequest("Email ya está registrado");

            var cliente = new Cliente
            {
                Nombre = dto.Nombre,
                ApellidoPaterno = dto.ApellidoPaterno,
                ApellidoMaterno = dto.ApellidoMaterno,
                Calle = dto.Calle,
                NumeroExterior = dto.NumeroExterior,
                NumeroInterior = dto.NumeroInterior,
                Colonia = dto.Colonia,
                Municipio = dto.Municipio,
                Estado = dto.Estado,
                Email = dto.Email
            };

            _clienteService.RegisterCliente(cliente, dto.Password);
            return Ok("Cliente registrado correctamente");
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] ClienteLoginDto dto)
        {
            var cliente = _clienteService.GetClienteByEmail(dto.Email);
            if (cliente == null || !_authService.VerifyPassword(dto.Password, cliente.Password))
                return Unauthorized("Email o contraseña incorrectos");

            var token = _authService.GenerateJwtToken(cliente);
            return Ok(new { Token = token , Tipo = cliente.Tipo, idCliente = cliente.IdCliente });
        }
    }

}
