using DemoAPI.DTOs.Expense;

namespace DemoAPI.Services.Interfaces
{
    public interface IReportService
    {
        Task<MonthlyExpenseReportDTO> GetMonthlyReportAsync(int UserID, int Month, int Year);
    }
}
