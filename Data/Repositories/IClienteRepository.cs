using Entitys.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public interface IClienteRepository
    {
        Cliente GetClienteByEmail(string email);
        void AddCliente(Cliente cliente);
        Cliente GetClienteById(int id);
    }

}
