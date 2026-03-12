namespace DemoAPI.DTOs.Expense
{
    public class ExpenseResponseDTO
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public DateTime ExpenseDate { get; set; }

        public string CategoryName { get; set; }
    }
}
