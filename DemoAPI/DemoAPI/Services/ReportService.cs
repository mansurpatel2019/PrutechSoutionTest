using DemoAPI.Data;
using DemoAPI.DTOs.Expense;
using DemoAPI.DTOs.Reports;
using DemoAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace DemoAPI.Services
{
    public class ReportService : IReportService
    {
        private readonly ExpenseDbContext _expenseDbContext;
        public ReportService(ExpenseDbContext expenseDbContext) 
        {
            _expenseDbContext = expenseDbContext;
        }
        public async Task<MonthlyExpenseReportDTO> GetMonthlyReportAsync(int UserID, int Month, int Year)
        {
           var expenses=await _expenseDbContext.Expenses.Include(e=>e.Category).
                Where(e=>e.UserId == UserID &&
                e.Date.Month == Month &&
                e.Date.Year == Year).ToListAsync();

            var Report = new MonthlyExpenseReportDTO
            {
                UserId = UserID,
                Month = Month,
                Year = Year,
                TotalAmount = expenses.Sum(e => e.Amount),
                CategoryBreakdown = expenses.GroupBy(e => e.Category.Name)
                .Select(e => new CategoryExpenseDTO
                {
                    CategoryName = e.Key,
                    TotalAmount = e.Sum(e => e.Amount)
                }).ToList()
            };
             return Report;   
        }
        
    }
}
