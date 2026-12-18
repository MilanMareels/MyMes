using MyMes.Domain.Product;

namespace MyMes.Infrastructure.Repositorys.Interfaces
{
    public interface IProductsRepository
    {
        Task<IEnumerable<Product>> GetProducts();
        Task AddProduct(Product product);
    }
}
