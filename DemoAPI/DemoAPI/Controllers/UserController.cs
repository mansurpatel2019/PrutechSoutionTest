using DemoAPI.Data;
using DemoAPI.DTOs;
using DemoAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices.Marshalling;

namespace DemoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly ExpenseDbContext expenseDbContext;
        public UserController(ExpenseDbContext _expenseDbContext)
        {
            expenseDbContext = _expenseDbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await expenseDbContext.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(user);
            }

        }
        [HttpPost]
        public async Task<IActionResult> AddUser(UsersDTO user)
        {
            if (user != null)
            {
                var NewUser = new Users
                {
                    Name = user.Name,
                    Email = user.Email

                };

                expenseDbContext.Users.Add(NewUser);
                await expenseDbContext.SaveChangesAsync();
                return CreatedAtAction(nameof(GetUserById), new {id=NewUser.Id}, NewUser);
            }
            else
            {
                return BadRequest();
            }
        }
    }
}
