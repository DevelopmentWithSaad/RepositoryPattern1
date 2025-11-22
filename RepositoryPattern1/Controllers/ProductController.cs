using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RepositoryPattern1.Models;
using RepositoryPattern1.Services;

namespace RepositoryPattern1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductService _productService;
        public ProductController(ProductService productService)
        {
            _productService = productService;
        }

        [HttpGet("GetAllProducts")]
        public async Task<IActionResult> GetAllProducts()
        {
            var records = await _productService.GetAllAsync();
            return Ok(records);
        }

        [HttpGet("GetProductById/{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var records = await _productService.GetAsync(id);
            if (records == null)
            {
                return NotFound("Product not found");
            }
            return Ok(records);
        }

        [HttpPost("SaveProduct")]
        public async Task<IActionResult> SaveProduct([FromBody] Product obj)
        {
            var exist = await _productService.ProductNameExistAsync(obj.Name);
            if (exist)
            {
                return Conflict(new { message = "Name already exist" });
            }
            var record = await _productService.AddAsync(obj);
            return Ok(record);
        }

        [HttpPut("UpdateCategory")]
        public async Task<IActionResult> UpdateCategory([FromBody] Product obj)
        {
            var exist = await _productService.ProductNameExistForEditAsync(obj.Name, obj.Id);
            if (exist)
            {
                return Conflict(new { message = "Name already exist" });
            }
            var record = await _productService.UpdateAsync(obj);
            return Ok(record);
        }

        [HttpDelete("DeleteProduct/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var exist = await _productService.GetAsync(id);
            if (exist == null)
            {
                return NotFound("Product not found");
            }
            var res = await _productService.DeleteAsync(id);
            return Ok(res);
        }
    }
}
