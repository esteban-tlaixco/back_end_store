using store_net.Entities;
using System.Collections.Generic;

namespace store_net.Data
{
    public interface IClienteDao
    {
        public List<Cliente> all();

        public List<Cliente> findById(int id);

        public int save(Cliente request);

        public int update(Cliente request);

        public int delete(int id);
    }
}
