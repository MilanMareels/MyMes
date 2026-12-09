using MyMesInfrastructure.Domain.Product;

namespace MyMesCore.Services.Interfaces
{
    public interface IProductsService
    {
        Task<IEnumerable<Product>> GetProducts();

        Task AddProduct(Product product);
    }
}
