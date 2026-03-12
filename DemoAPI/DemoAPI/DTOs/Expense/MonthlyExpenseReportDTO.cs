using DemoAPI.DTOs.Reports;

namespace DemoAPI.DTOs.Expense
{
    public class MonthlyExpenseReportDTO
    {
        public int UserId{ get; set; }
        public int Month{ get; set; }
        public int Year { get; set; }
        public decimal TotalAmount{ get; set; }
        public List<CategoryExpenseDTO> CategoryBreakdown { get; set; } = new();
    }
}
