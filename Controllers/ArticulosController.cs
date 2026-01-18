using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using store_net.Business;
using store_net.Entities;
using store_net.Entities.dtos;
using System.Collections.Generic;

namespace store_net.Controllers
{
    [Route("api/articulos")]
    [ApiController]
    public class ArticulosController : ControllerBase
    {
        private readonly IArticuloService articuloService;

        public ArticulosController(IArticuloService articuloService)
        {
            this.articuloService = articuloService;

        }

        [HttpGet]
        public List<Articulo> all()
        {
            return articuloService.all();
        }

        [HttpGet("{codigo}")]
        public Articulo find([FromRoute] string codigo)
        {
            return articuloService.findById(codigo);
        }

        [HttpPost("save")]
        public int guardar([FromBody] ArticuloRequest request)
        {
            return articuloService.save(request);
        }

        [HttpPut("update")]
        public int update([FromBody] Articulo request)
        {
            return articuloService.update(request);
        }

        [HttpDelete("{codigo}")]
        public void delete([FromRoute] string codigo)
        {
            articuloService.delete(codigo);
        }
    }
}
