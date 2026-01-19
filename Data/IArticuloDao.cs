using store_net.Entities;
using store_net.Entities.dtos;
using System.Collections.Generic;

namespace store_net.Data
{
    public interface IArticuloDao
    {
        public List<Articulo> all();

        public List<Articulo> findById(string codigo);

        public int save(Articulo request);

        public int update(Articulo request);

        public int save_articulo_tienda(string codigo, int idTienda);

        public int delete(string codigo);

        public int delete_articulo_tienda(string codigo);

        public List<Articulo> findByCodigo(string codigo);

        public List<ArticuloVentaDto> articulosVenta(int id);
    }
}
