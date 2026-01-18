using store_net.Data;
using store_net.Entities.dtos;
using store_net.Utils;
using System.Collections.Generic;
using System.Linq;

namespace store_net.Business
{
    public class CarritoService : ICarritoService
    {
        private readonly ICarritoDao carritoDao;

        public CarritoService(ICarritoDao carritoDao)
        {
            this.carritoDao = carritoDao;
        }

        public GenericResponse agregarArticulo(ArticuloCarritoRequest request)
        {
            GenericResponse response = new GenericResponse();

            //Validamos que np este en el carro antes de guardar
             List<ArticuloCarritoDto> carrito = carritoDao.buscarArticuloCarrito(request);
            if (carrito.Count == 1)
            {
                //Modificamos la cantidad +1
                request.cantidad = (carrito.FirstOrDefault().cantidad + 1);
                try
                {
                    carritoDao.update(request);
                    response.success = true;
                }
                catch (System.Exception)
                {

                    throw;
                }

            }
            else
            {
                carritoDao.agregarArticulo(request);
                response.success = true;
            }


                return response;
        }
    }
}
