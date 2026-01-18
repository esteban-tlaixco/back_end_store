using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using store_net.Business;
using store_net.Entities;
using System.Collections.Generic;

namespace store_net.Controllers
{
    [Route("api/clientes")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteService clienteService;
        public ClientesController(IClienteService clienteService) {
            this.clienteService = clienteService;
        }

        [HttpGet]
        public List<Cliente> all()
        {
            return clienteService.all();
        }

        [HttpGet("{id}")]
        public Cliente find([FromRoute] int id)
        {
            return clienteService.findById(id);
        }

        [HttpPost("save")]
        public int guardar([FromBody] Cliente request)
        {
            return clienteService.save(request);
        }

        [HttpPut("update")]
        public int update([FromBody] Cliente request)
        {
            return clienteService.update(request);
        }

        [HttpDelete("{id}")]
        public void delete([FromRoute] int id)
        {
            clienteService.delete(id);
        }
    }
}
