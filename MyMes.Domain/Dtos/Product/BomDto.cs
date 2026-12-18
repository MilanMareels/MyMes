namespace MyMes.Domain.Dtos.Product
{
    public class BomDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public string MeasureType { get; set; }
        public decimal Quantity { get; set; }
        public int Sequence { get; set; }
    }
}
