using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using E_Commerce.Interfaces;


using E_Commerce.Core;
using E_Commerce.Models;
namespace E_Commerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {

            Category? category = _categoryService.GetCategoryById(id);
            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            IEnumerable<Category>? categories = _categoryService.GetAllCategories();
            if (categories == null)
            { return NotFound(); }
            return Ok(categories);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Category category)
        {
            if (ModelState.IsValid == true)
            {
                _categoryService.CreateCategory(category);
                return CreatedAtAction(nameof(GetById), new { id = category.id }, category);
            }
            return BadRequest();
        }

        [HttpPut("{id:int}")]
        public IActionResult Edit(int id, Category category)
        {

            UpdateResult result = _categoryService.UpdateCategory(id, category);
            if (result == UpdateResult.Success)
            {
                return NoContent();
            }
            else if (result == UpdateResult.ValidationError)
            {
                return BadRequest("Invalid ID");
            }
            return BadRequest("Invalid Request");

        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            try
            {
                UpdateResult result = _categoryService.DeleteCategory(id);
                if (result == UpdateResult.Success)
                    return NoContent();
                else
                    return BadRequest("Invalid ID");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            
        }

    }
}
