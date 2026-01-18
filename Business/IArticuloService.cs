using store_net.Entities;
using store_net.Entities.dtos;
using System.Collections.Generic;

namespace store_net.Business
{
    public interface IArticuloService
    {
        public List<Articulo> all();

        public List<ArticuloVentaDto> articulosVenta(int id);

        public Articulo findById(string codigo);

        public int save(ArticuloRequest request);

        public int update(Articulo request);

        public int delete(string codigo);

    }
}
