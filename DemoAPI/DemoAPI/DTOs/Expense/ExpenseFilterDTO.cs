namespace DemoAPI.DTOs.Expense
{
    public class ExpenseFilterDTO
    {
        public int? UserId{ get; set; }
        public int? CategoryId{ get; set; }
        public DateTime? FromDate{ get; set; }
        public DateTime? ToDate { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string? Sortby { get; set; } = "date";
        public string? SortOrder { get; set; } = "desc";
    }
}
