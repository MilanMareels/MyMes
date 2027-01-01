using MyMes.Domain.Dtos.Product;

namespace MyMes.Domain.Dtos.WMS
{
    public class LotDto
    {
        public decimal Amount { get; set; }
        public string MeasureType { get; set; }
        public ProductDto Product { get; set; }
    }
}
