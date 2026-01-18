using System;

namespace store_net.Entities
{
    public class ClienteArticulo
    {
        public int id_cliente { get; set; }
        public string codigo_articulo { get; set; }
        public DateTime fecha { get; set; }
    }
}
