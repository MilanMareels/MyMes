using MyMes.Domain.Dtos.Product;
using MyMes.Domain.Mappings;
using MyMes.Core.Services.Interfaces;
using MyMes.Domain.Product;
using MyMes.Infrastructure.Repositorys.Interfaces;

namespace MyMes.Core.Services
{
    public class ProductsService(IProductsRepository productsRepository, ProductMapper mapper) : IProductsService
    {
        public async Task AddProduct(ProductDto productDto)
        {
            Product newProduct = mapper.ToEntity(productDto);
            await productsRepository.AddProduct(newProduct);
        }

        public async Task<IEnumerable<ProductDto>> GetProducts()
        {
            var products = await productsRepository.GetProducts();
            return mapper.ToDtos(products);
        }
    }
}
