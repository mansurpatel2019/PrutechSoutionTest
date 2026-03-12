using DemoAPI.DTOs;
using DemoAPI.DTOs.Expense;
using DemoAPI.Models;

namespace DemoAPI.Services.Interfaces
{
    public interface IExpenseService
    {
        Task<int> AddExpenseAsync(CreateExpenseDTO createExpenseDTO);
        Task<PagedResponseDTO<ExpenseResponseDTO>> GetExpenseAsync(ExpenseFilterDTO expenseFilterDTO);
        Task<ExpenseResponseDTO> GetExpenseByIDAsync(int id);
        Task<bool> UpdateExpenseAsync(int id,UpdateExpenseDTO dto);
        Task<bool> DeleteExpenseAsync(int id);
    }
}
