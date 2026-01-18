using store_net.Entities.dtos;
using store_net.Utils;
using System.Collections.Generic;

namespace store_net.Data
{
    public interface ICarritoDao
    {
        public bool agregarArticulo(ArticuloCarritoRequest articuloCarritoRequest);

        public bool update(ArticuloCarritoRequest request);

        public List<ArticuloCarritoDto> buscarArticuloCarrito(ArticuloCarritoRequest request);
    }
}
