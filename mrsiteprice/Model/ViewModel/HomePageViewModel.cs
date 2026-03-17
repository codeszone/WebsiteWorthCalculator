using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using mrsiteprice.Website.Model;

namespace mrsiteprice.Model.ViewModel
{
    public class HomePageViewModel
    {
        [Required(ErrorMessage = "Please enter domain url")]
        [RegularExpression(@"^[a-zA-Z0-9.-]+([\-\]{1}[a-zA-Z0-9]+)*\.[a-zA-Z]+", ErrorMessage = "Please enter valid domian url")]
        //[RegularExpression(@"/((?:https?\:\/\/|www\.)(?:[-a-z0-9]+\.)*[-a-z0-9]+.*)/i", ErrorMessage = "Please enter valid domian url")]
        //[RegularExpression(@"^(www.|[a-zA-Z].)[a-zA-Z0-9\-]+\.([a-zA-Z])(\:[0-9]+)*(/($|[a-zA-Z0-9\.\,\;\?\'\\\+&amp;%\$#\=~_\-]+))*$", ErrorMessage = "Please enter valid domian url")]
        public string domainUrl { get; set; }

        public bool isValidModel { get; set; }

        public Int64 TotalCalculatedDomain { get; set; }

        public List<SeoWebsitesData> TopDomainByWorth { get; set; }

        public List<SeoWebsitesData> TopDomainByAlexaRank { get; set; }

        public List<SeoWebsitesData> RecentlyAnalyzeWebsite { get; set; }

        public List<SeoWebsitesData> RecentlyViewedWebsite { get; set; }
    }
}


//^(www.|[a-zA-Z].)[a-zA-Z0-9\-]+\.(com|edu|gov|mil|net|org|biz|info|name|museum|us|ca|uk)(\:[0-9]+)*(/($|[a-zA-Z0-9\.\,\;\?\'\\\+&amp;%\$#\=~_\-]+))*$


//^([a-zA-Z0-9]([a-zA-Z0-9\-]{0,61}[a-zA-Z0-9])?\.)+[a-zA-Z]{2,6}$