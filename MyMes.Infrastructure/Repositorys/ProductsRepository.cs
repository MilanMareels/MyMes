using Microsoft.EntityFrameworkCore;
using MyMes.Infrastructure.Context;
using MyMes.Domain.Product;
using MyMes.Infrastructure.Repositorys.Interfaces;

namespace MyMes.Infrastructure.Repositorys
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
            return await _context.Products.Include(x => x.Bom).Include(x => x.Version).Include(x => x.Packaging).ToListAsync();
        }
    }
}
