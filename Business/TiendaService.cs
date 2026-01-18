using store_net.Data;
using store_net.Entities;
using System.Collections.Generic;
using System.Linq;

namespace store_net.Business
{
    public class TiendaService : ITiendaService
    {
        private readonly ITiendaDao tiendaDao;
        public TiendaService(ITiendaDao tiendaDao)
        {
            this.tiendaDao = tiendaDao;
        }

        public int delete(int id)
        {
            return tiendaDao.delete(id);
        }

        public Tienda findById(int id)
        {
            return tiendaDao.findById(id).FirstOrDefault();
        }

        public int save(Tienda request)
        {
            try
            {
                return tiendaDao.save(request);
            }
            catch (System.Exception ex)
            {

                return -1;
            }
        }

        public List<Tienda> all()
        {
            return tiendaDao.all();
        }

        public int update(Tienda request)
        {
            return tiendaDao.update(request);
        }
    }
}
