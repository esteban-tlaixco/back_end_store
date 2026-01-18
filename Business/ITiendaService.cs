using store_net.Entities;
using System.Collections.Generic;

namespace store_net.Business
{
    public interface ITiendaService
    {
        public List<Tienda> all();

        public Tienda findById(int id);

        public int save(Tienda request);

        public int update(Tienda request);

        public int delete(int id);
    }
}
