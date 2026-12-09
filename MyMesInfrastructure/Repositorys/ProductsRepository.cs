using Microsoft.EntityFrameworkCore;
using MyMesInfrastructure.Context;
using MyMesInfrastructure.Domain.Product;
using MyMesInfrastructure.Repositorys.Interfaces;

namespace MyMesInfrastructure.Repositorys
{
    public class ProductsRepository(MyMesContext _context) : IProductsRepository
    {
        public async Task AddProduct(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Product>> GetProducts()
        {
            return await _context.Products.ToListAsync();
        }
    }
}
