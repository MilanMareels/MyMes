namespace MyMes.Domain.Product
{
    public class Bom : MesEntity
    {
        public Product Product { get; set; }
        public Guid ProductId { get; set; }

        public Product ComponentProduct { get; set; }
        public Guid ComponentProductId { get; set; }
        public string MeasureType { get; set; }
        public decimal Quantity { get; set; }
        public int Sequence { get; set; }
    }
}
