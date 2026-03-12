namespace DemoAPI.Models
{
    public class Categories
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public ICollection<Expenses> Expenses { get; set; }
    }
}
