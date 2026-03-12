namespace DemoAPI.Models
{
    public class Users
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public ICollection<Expenses> Expenses { get; set; } = new List<Expenses>();
    }
}
