namespace MrSitePrice.Net8.Models
{
    public class PagedList<T>
    {
        public List<T>? Content { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalRows { get; set; }

        public int TotalPages
        {
            get { return (int)Math.Ceiling((decimal)TotalRows / PageSize); }
        }
    }
}