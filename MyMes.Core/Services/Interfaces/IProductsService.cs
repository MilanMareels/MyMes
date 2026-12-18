using MyMes.Domain.Dtos.Product;
using MyMes.Domain.Product;

namespace MyMes.Core.Services.Interfaces
{
    public interface IProductsService
    {
        Task<IEnumerable<ProductDto>> GetProducts();

        Task AddProduct(ProductDto productDto);
    }
}
