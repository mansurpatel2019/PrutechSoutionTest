using DemoAPI.Data;
using DemoAPI.DTOs.Category;
using DemoAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DemoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        public readonly ExpenseDbContext expenseDbContext;
        public CategoryController(ExpenseDbContext _expenseDbContext) 
        {
            expenseDbContext = _expenseDbContext;
        }
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            return Ok(await expenseDbContext.Categories.ToListAsync());
        }
        [HttpPost]
        public async Task<IActionResult> AddCategory(CategoriesDTO category)
        {
            if (category == null)
            {
                return BadRequest();
            }
            else
            {
                if(await expenseDbContext.Categories.AnyAsync(c=>c.Name==category.Name))
                {
                    return BadRequest(new { Message = "Category already exists" });
                }
                var NewCategory = new Categories { 
                Name=category.Name
                };
                expenseDbContext.Categories.Add(NewCategory);
                await expenseDbContext.SaveChangesAsync();
                return CreatedAtAction(nameof(GetCategories), category);
            }
        }
    }
}
