using Entitys.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public interface IClienteService
    {
        Cliente GetClienteByEmail(string emai);
        Cliente GetClienteById(int id);
        void RegisterCliente(Cliente cliente, string password);
    }

}
