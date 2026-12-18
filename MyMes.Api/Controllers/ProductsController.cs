using Microsoft.AspNetCore.Mvc;
using MyMes.Domain.Dtos.Product;
using MyMes.Core.Services.Interfaces;

namespace MyMes.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IProductsService productsService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await productsService.GetProducts();
            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] ProductDto productDto)
        {
            await productsService.AddProduct(productDto);
            return Created();
        }
    }
}
