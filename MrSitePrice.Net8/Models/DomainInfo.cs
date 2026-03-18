namespace MrSitePrice.Net8.Models
{
    public class DomainInfo
    {
        public string? DomainID { get; set; }
        public string? DomainURL { get; set; }
        public bool IsActive { get; set; }
        public int DaysBefore { get; set; }
    }
}