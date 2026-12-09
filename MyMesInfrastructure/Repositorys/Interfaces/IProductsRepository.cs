using MyMesInfrastructure.Domain.Product;

namespace MyMesInfrastructure.Repositorys.Interfaces
{
    public interface IProductsRepository
    {
        Task<IEnumerable<Product>> GetProducts();

        Task AddProduct(Product product);
    }
}
