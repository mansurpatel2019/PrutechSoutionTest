namespace DemoAPI.Models
{
    public class Expenses
    {

        public int Id { get; set; }
        public int? UserId { get; set; }
        public Users? User { get; set; }
        public int? CategoryId { get; set; }
        public Categories? Category { get; set; }
        
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string? Description { get; set; }
    }
}
