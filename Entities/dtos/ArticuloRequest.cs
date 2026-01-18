namespace store_net.Entities.dtos
{
    public class ArticuloRequest
    {
        public string codigo { get; set; }
        public string descripcion { get; set; }
        public decimal precio { get; set; }
        public string imagen { get; set; }
        public double stock { get; set; }

        public int id_tienda { get; set; }
    }
}
