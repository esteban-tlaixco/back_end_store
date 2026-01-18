namespace store_net.Entities.dtos
{
    public class ArticuloCarritoRequest
    {
        public string codigo { get; set; }
        public int id_cliente { get; set; }
        public int cantidad { get; set; }
    }
}
