using store_net.Entities.dtos;
using store_net.Utils;

namespace store_net.Business
{
    public interface ICarritoService
    {
        public GenericResponse agregarArticulo(ArticuloCarritoRequest articuloCarritoRequest);
    }
}
