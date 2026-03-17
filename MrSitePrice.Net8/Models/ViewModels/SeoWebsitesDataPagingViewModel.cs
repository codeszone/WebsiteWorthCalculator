namespace MrSitePrice.Net8.Models.ViewModels
{
    public class SeoWebsitesDataPagingViewModel
    {
        public PagedList<SeoWebsitesData>? PagedListObj { get; set; }
        public Pager? Pager { get; set; }
        public string? ParamValue { get; set; }
    }
}