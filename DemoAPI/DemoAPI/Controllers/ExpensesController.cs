using DemoAPI.Data;
using DemoAPI.DTOs;
using DemoAPI.DTOs.Expense;
using DemoAPI.Models;
using DemoAPI.Repositories;
using DemoAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace DemoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExpensesController : ControllerBase
    {
        private readonly IExpenseService _expenseService;
        public ExpensesController(IExpenseService expenseService)
        {
            _expenseService =expenseService;
        }
        
        //Get by Id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetExpenseById(int id)
        {
            var expense = await _expenseService.GetExpenseByIDAsync(id);
            if (expense != null)
            {
                return Ok(expense);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetExpenses([FromQuery] ExpenseFilterDTO filter)
        {
            var expenses= await _expenseService.GetExpenseAsync(filter);
            return Ok(expenses);
        }

        //Insert records
        [HttpPost]
        public async Task<IActionResult> AddExpense([FromBody]CreateExpenseDTO expense)
        {
            var expenseID=await _expenseService.AddExpenseAsync(expense);
            return CreatedAtAction(nameof(GetExpenseById),new {id=expenseID}, new { id = expenseID });
        }

        //Update records
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateExpense(int id, UpdateExpenseDTO UpdatedExpense)
        {
            var updatedExpense =await _expenseService.UpdateExpenseAsync(id, UpdatedExpense);
            if(!updatedExpense)
            {
                return NotFound();
            }
            return NoContent();
          
        }
        //Delete expense
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExpense(int id)
        {
            var deleted = await _expenseService.DeleteExpenseAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }

    }
}
