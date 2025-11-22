using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using RepositoryPattern1.Models;
using RepositoryPattern1.Services;

namespace RepositoryPattern1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryService _categoryService;
        public CategoryController(CategoryService categoryService)
        {
            _categoryService=categoryService;
        }

        [HttpGet("GetAllCategories")]
        public async Task<IActionResult> GetAllCategories()
        {
            var records= await _categoryService.GetAllAsync();
            return Ok(records);
        }

        [HttpGet("GetCategoryById/{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var records = await _categoryService.GetAsync(id);
            if(records == null)
            {
                return NotFound("Category not found");
            }
            return Ok(records);
        }

        [HttpPost("SaveCategory")]
        public async Task<IActionResult> SaveCategory([FromBody] Category obj)
        {
            var exist = await _categoryService.CategoryNameExistAsync(obj.Name);
            if(exist)
            {
                return Conflict(new { message = "Name already exist" });
            }
            var record=await _categoryService.AddAsync(obj);
            return Ok(record);
        }

        [HttpPut("UpdateCategory")]
        public async Task<IActionResult> UpdateCategory([FromBody] Category obj)
        {
            var exist = await _categoryService.CategoryNameExistForEditAsync(obj.Name, obj.Id);
            if (exist)
            {
                return Conflict(new { message = "Name already exist" });
            }
            var record = await _categoryService.UpdateAsync(obj);
            return Ok(record);
        }

        [HttpDelete("DeleteCategory/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var exist = await _categoryService.GetAsync(id);
            if(exist == null)
            {
                return NotFound("Category not found");
            }
            var res=await _categoryService.DeleteAsync(id);
            return Ok(res);
        }

    }
}
