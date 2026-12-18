using MyMes.Domain.Product;

namespace MyMes.Domain.Dtos.Product
{
    public class ProductDto
    {
        public Guid Id { get; set; }
        public string Sku { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public VersionDto Version { get; set; }
        public string MeasureType { get; set; }
        public ItemType ItemType { get; set; }
        public IEnumerable<BomDto>? Bom { get; set; }
        public PackagingDto Packaging { get; set; }
    }
}
