using store_net.Entities;
using System.Collections.Generic;

namespace store_net.Business
{
    public interface IClienteService
    {
        public List<Cliente> all();

        public Cliente findById(int id);

        public int save(Cliente request);

        public int update(Cliente request);

        public int delete(int id);
    }
}
