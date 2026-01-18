namespace store_net.Entities.dtos
{
    public class ArticuloVentaDto
    {
        public string codigo { get; set; }
        public string descripcion { get; set; }
        public decimal precio { get; set; }
        public string imagen { get; set; }
        public double stock { get; set; }
        public string tienda { get; set; }
        public int apartados { get; set; }
    }
}
