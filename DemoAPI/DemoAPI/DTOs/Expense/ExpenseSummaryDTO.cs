namespace DemoAPI.DTOs.Expense
{
    public class ExpenseSummaryDTO
    {
        public string GroupName { get; set; }   // Month or Category
        public decimal TotalAmount { get; set; }
    }
}
