namespace MyMes.Domain.WMS
{
    public class Lot : MesEntity
    {
        public decimal Amount { get; set; }
        public string MeasureType { get; set; }
        public Product.Product Product { get; set; }
    }
}
