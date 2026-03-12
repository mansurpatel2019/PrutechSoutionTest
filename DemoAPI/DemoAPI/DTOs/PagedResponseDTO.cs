namespace DemoAPI.DTOs
{
    public class PagedResponseDTO<T>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages =>
    PageSize <= 0 ? 0 : (int)Math.Ceiling((double)TotalRecords / PageSize);

        public IEnumerable<T> Data { get; set; } = new List<T>();
    }
}
