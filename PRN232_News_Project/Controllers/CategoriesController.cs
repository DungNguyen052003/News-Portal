using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232_News_Project.DTOs;
using PRN232_News_Project.Interfaces;

namespace PRN232_News_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET: api/Categories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDTO>>> GetCategories()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return Ok(categories);
        }

        // GET: api/Categories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDTO>> GetCategory(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }

        // GET: api/Categories/WithPostCount
        [HttpGet("WithPostCount")]
        public async Task<ActionResult<IEnumerable<CategoryDTO>>> GetCategoriesWithPostCount()
        {
            var categories = await _categoryService.GetCategoriesWithPostCountAsync();
            return Ok(categories);
        }

        // PUT: api/Categories
        [HttpPut]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> PutCategory(CategoryUpdateDTO categoryDto)
        {
            if (!await _categoryService.CategoryExistsAsync(categoryDto.CategoryId))
            {
                return NotFound();
            }

            if (await _categoryService.CategoryNameExistsAsync(categoryDto.Name))
            {
                return BadRequest("Tên danh mục đã tồn tại");
            }

            var updatedCategory = await _categoryService.UpdateCategoryAsync(categoryDto);
            return Ok(updatedCategory);
        }

        // POST: api/Categories
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<CategoryDTO>> PostCategory(CategoryCreateDTO categoryDto)
        {
            if (await _categoryService.CategoryNameExistsAsync(categoryDto.Name))
            {
                return BadRequest("Tên danh mục đã tồn tại");
            }

            var createdCategory = await _categoryService.CreateCategoryAsync(categoryDto);
            return CreatedAtAction(nameof(GetCategory), new { id = createdCategory.CategoryId }, createdCategory);
        }

        // DELETE: api/Categories/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            if (!await _categoryService.CategoryExistsAsync(id))
            {
                return NotFound();
            }

            var result = await _categoryService.DeleteCategoryAsync(id);
            if (!result)
            {
                return BadRequest("Không thể xóa danh mục này");
            }

            return NoContent();
        }
    }
} 