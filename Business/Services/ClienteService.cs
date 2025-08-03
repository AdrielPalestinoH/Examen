using Data.Repositories;
using Entitys.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BCrypt.Net;
using System.Threading.Tasks;

namespace Business.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _clienteRepository;

        public ClienteService(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        public Cliente GetClienteByEmail(string email)
        {
            return _clienteRepository.GetClienteByEmail(email);
        }

        public Cliente GetClienteById(int id)
        {
            return _clienteRepository.GetClienteById(id);
        }

        public void RegisterCliente(Cliente cliente, string password)
        {
            cliente.Password = BCrypt.Net.BCrypt.HashPassword(password);
            _clienteRepository.AddCliente(cliente);
        }
    }
}
