using MyMes.Domain.Dtos.Product;

namespace MyMes.Core.Services.Interfaces
{
    public interface IProductsService
    {
        Task<IEnumerable<ProductDto>> GetProducts();

        Task AddProduct(ProductDto productDto);
    }
}
