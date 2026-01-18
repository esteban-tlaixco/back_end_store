using store_net.Entities;
using System.Collections.Generic;

namespace store_net.Data
{
    public interface ITiendaDao
    {
        public List<Tienda> all();

        public List<Tienda> findById(int id);

        public int save(Tienda request);

        public int update(Tienda request);

        public int delete(int id);
    }
}
