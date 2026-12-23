using MyMes.Domain.Dtos.Product;
using MyMes.Domain.Product;
using Riok.Mapperly.Abstractions;
using BomEntity = MyMes.Domain.Product.Bom;
using ProductEntity = MyMes.Domain.Product.Product;

namespace MyMes.Domain.Mappings
{
    [Mapper]
    public partial class ProductMapper
    {
        public partial IEnumerable<ProductDto> ToDtos(IEnumerable<ProductEntity> query);
        public partial ProductDto ToDto(ProductEntity product);
        public partial ProductEntity ToEntity(ProductDto productDto);

        [MapProperty(nameof(BomEntity.ComponentProductId), nameof(BomDto.ProductId))]
        [MapProperty(nameof(BomEntity.ComponentProduct.Name), nameof(BomDto.ProductName))]
        public partial BomDto ToBomDto(BomEntity bom);

        [MapProperty(nameof(BomDto.ProductId), nameof(BomEntity.ComponentProductId))]
        public partial BomEntity ToBomEntity(BomDto bomDto);
    }
}
