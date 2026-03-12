using DemoAPI.Data;
using DemoAPI.DTOs.Expense;
using DemoAPI.Services.Interfaces;
using DemoAPI.Models;
using Microsoft.EntityFrameworkCore;
using DemoAPI.DTOs;

namespace DemoAPI.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly ExpenseDbContext expenseDbContext;
        public ExpenseService(ExpenseDbContext _expenseDbContext)
        {
            this.expenseDbContext = _expenseDbContext;
        }

        public async Task<int> AddExpenseAsync(CreateExpenseDTO createExpenseDTO)
        {
            var expense = new Expenses
            {
                Amount = createExpenseDTO.Amount,
                CategoryId = createExpenseDTO.CategoryId,
                UserId = createExpenseDTO.UserId,
                Date = createExpenseDTO.ExpenseDate,
                Description = createExpenseDTO.Description
            };
             expenseDbContext.Expenses.Add(expense);
            await expenseDbContext.SaveChangesAsync();
            return expense.Id;
        }

        public async Task<bool> DeleteExpenseAsync(int id)
        {
            var expense=await expenseDbContext.Expenses.FindAsync(id);
            if (expense == null)
            {
                return false;
            }
            expenseDbContext.Expenses.Remove(expense);
            await expenseDbContext.SaveChangesAsync();
            return true;

        }

        public async Task<PagedResponseDTO<ExpenseResponseDTO>> GetExpenseAsync(ExpenseFilterDTO expenseFilterDTO)
        {
            int PageNumber = expenseFilterDTO.PageNumber > 0 ? expenseFilterDTO.PageNumber : 1;
            int PageSize = expenseFilterDTO.PageSize > 0 ? expenseFilterDTO.PageSize : 10;
            var query = expenseDbContext.Expenses.Include(e => e.Category).AsQueryable();
            if (expenseFilterDTO.CategoryId.HasValue)
            {
                query = query.Where(e => e.CategoryId == expenseFilterDTO.CategoryId);
            }
            if (expenseFilterDTO.UserId.HasValue)
            {
                query = query.Where(e => e.UserId == expenseFilterDTO.UserId);
            }
            if (expenseFilterDTO.FromDate.HasValue)
            {
                query = query.Where(e => e.Date == expenseFilterDTO.FromDate);
            }
            if (expenseFilterDTO.MaxAmount.HasValue)
            {
                query = query.Where(e => e.Amount <= expenseFilterDTO.MaxAmount.Value);
            }
            if (expenseFilterDTO.MinAmount.HasValue)
            {
                query = query.Where(e => e.Amount >= expenseFilterDTO.MaxAmount);
            }

            query = expenseFilterDTO.Sortby?.ToLower() switch
            { 
                "amount" => expenseFilterDTO.SortOrder == "asc" ?
                query.OrderBy(r => r.Amount) : query.OrderByDescending(r => r.Amount),

            "category" => expenseFilterDTO.SortOrder == "asc" ?
                query.OrderBy(r => r.Category.Name) :
                query.OrderByDescending(r => r.Category.Name),

            _ => expenseFilterDTO.SortOrder == "asc" ?
                query.OrderBy(r => r.Date) : query.OrderByDescending(r => r.Date)
                };
                
            var totalRecords= await query.CountAsync();
            var expenses= await query.OrderByDescending(x=>x.Date)
                .Skip((PageNumber-1) * PageSize)
                .Take(PageSize)
                .Select(e => new ExpenseResponseDTO
            {
                Id = e.Id,
                Amount = e.Amount,
                CategoryName = e.Category.Name,
                Description=e.Description,
                ExpenseDate=e.Date

            }).ToListAsync();

            return new PagedResponseDTO<ExpenseResponseDTO>
            {
                PageNumber = PageNumber,
                PageSize=PageSize,
                TotalRecords=totalRecords,
                Data=expenses
            };
        }

        public async Task<ExpenseResponseDTO?> GetExpenseByIDAsync(int id)
        {
            return await expenseDbContext.Expenses.Include(e => e.Category).
                Where(e => e.Id == id).
                Select(e => new ExpenseResponseDTO
            {
                Id = e.Id,
                Amount = e.Amount,
                CategoryName = e.Category.Name,
                Description = e.Description,
                ExpenseDate = e.Date
            }).FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateExpenseAsync(int id, UpdateExpenseDTO dto)
        {
            var expense = await expenseDbContext.Expenses.FindAsync(id);
            if (expense == null) 
            {
                return false;
            }
            expense.Amount = dto.Amount;
            expense.Description=dto.Description;
            expense.CategoryId=dto.CategoryId;
            expense.Date=dto.ExpenseDate;
                
            await expenseDbContext.SaveChangesAsync();
            return true;
            }
    }
}
