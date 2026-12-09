using MyMesCore.Services.Interfaces;
using MyMesInfrastructure.Domain.Product;
using MyMesInfrastructure.Repositorys.Interfaces;

namespace MyMesCore.Services
{
    public class ProductsService(IProductsRepository productsRepository) : IProductsService
    {
        public async Task AddProduct(Product product)
        {
            await productsRepository.AddProduct(product);
        }

        public async Task<IEnumerable<Product>> GetProducts()
        {
            return await productsRepository.GetProducts();
        }
    }
}
