using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using store_net.Business;
using store_net.Entities.dtos;
using store_net.Utils;
using System.Collections.Generic;

namespace store_net.Controllers
{
    [Route("api/carrito")]
    [ApiController]
    public class CarritoController : ControllerBase
    {
        private readonly IArticuloService articuloService;
        private readonly ICarritoService carritoService;
        public CarritoController(IArticuloService articuloService, ICarritoService carritoService = null)
        {
            this.articuloService = articuloService;
            this.carritoService = carritoService;
        }

        [HttpPost("articulos-venta")]
        public List<ArticuloVentaDto> articulosVenta([FromBody] ClienteRequest request)
        {
            return articuloService.articulosVenta(request.id);
        }

        [HttpPost("gregar-articulo")]
        public GenericResponse agregarArticulo(ArticuloCarritoRequest request)
        {
            return carritoService.agregarArticulo(request);
        }
    }
}
