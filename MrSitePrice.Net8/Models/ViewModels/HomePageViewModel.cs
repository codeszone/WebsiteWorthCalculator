using System.ComponentModel.DataAnnotations;

namespace MrSitePrice.Net8.Models.ViewModels
{
    public class HomePageViewModel
    {
        [Required(ErrorMessage = "Please enter domain url")]
        [RegularExpression(@"^[a-zA-Z0-9.-]+([\-\]{1}[a-zA-Z0-9]+)*\.[a-zA-Z]+", ErrorMessage = "Please enter valid domian url")]
        public string? domainUrl { get; set; }

        public bool isValidModel { get; set; }

        public long TotalCalculatedDomain { get; set; }

        public List<SeoWebsitesData>? TopDomainByWorth { get; set; }

        public List<SeoWebsitesData>? TopDomainByAlexaRank { get; set; }

        public List<SeoWebsitesData>? RecentlyAnalyzeWebsite { get; set; }

        public List<SeoWebsitesData>? RecentlyViewedWebsite { get; set; }
    }
}