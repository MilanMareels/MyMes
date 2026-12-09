using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyMesCore.Services.Interfaces;
using MyMesInfrastructure.Domain.Product;

namespace MyMesApi.Controllers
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
        public async Task<IActionResult> CreateProduct([FromBody] Product productDto)
        {
            await productsService.AddProduct(productDto);
            return Created();
        }
    }
}
