using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using store_net.Business;
using store_net.Entities;
using System.Collections.Generic;

namespace store_net.Controllers
{
    [Route("api/tiendas")]
    [ApiController]
    public class TiendasController : ControllerBase
    {
        private readonly ITiendaService tiendaService;

        public TiendasController(ITiendaService tiendaService)
        {
            this.tiendaService = tiendaService;
        }

        [HttpGet]
        public List<Tienda> all()
        {
            return tiendaService.all();
        }

        [HttpGet("{id}")]
        public Tienda find([FromRoute] int id)
        {
            return tiendaService.findById(id);
        }

        [HttpPost("save")]
        public int guardar([FromBody]Tienda request)
        {
            return tiendaService.save(request);
        }

        [HttpPut("update")]
        public int update([FromBody] Tienda request)
        {
            return tiendaService.update(request);
        }

        [HttpDelete("{id}")]
        public void delete([FromRoute] int id)
        {
            tiendaService.delete(id);
        }
    }
}
