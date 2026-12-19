using Microsoft.AspNetCore.Mvc;
using MyMes.Core.Services.Interfaces;
using MyMes.Domain.Dtos.Product;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyMes.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ERPController(IExternalMessagesQueService _service) : ControllerBase
    {
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        [HttpPost("product")]
        public async Task<IActionResult> CreateProduct([FromBody] ProductDto productDto)
        {
            await _service.CreateProductMessageQue(productDto);
            return Created();
        }
    }
}
