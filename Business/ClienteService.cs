using BCrypt.Net;
using Microsoft.Extensions.Configuration;
using store_net.Data;
using store_net.Entities;
using System.Collections.Generic;
using System.Linq;

namespace store_net.Business
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteDao clienteDao;

        public ClienteService(IClienteDao clienteDao, IConfiguration configuration)
        {
            this.clienteDao = clienteDao;
        }

        public List<Cliente> all()
        {
            return clienteDao.all();
        }

        public int delete(int id)
        {
            return clienteDao.delete(id);
        }

        public Cliente findById(int id)
        {
            return clienteDao.findById(id).FirstOrDefault();
        }

        public int save(Cliente request)
        {
            request.contrasenia = BCrypt.Net.BCrypt.HashPassword(request.contrasenia);
            return clienteDao.save(request);
        }

        public int update(Cliente request)
        {
            request.contrasenia = BCrypt.Net.BCrypt.HashPassword(request.contrasenia);
            return clienteDao.update(request);
        }
    }
}
