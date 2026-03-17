using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace mrsiteprice.Website.Model
{
    public class BlockService
    {
        public BlockService()
        {
            IsAllowGoogleAdsence = true;
            IsAllowGoogleAnalytics = true;
            IsAllowMediaAdsence = true;
            IsAllowOtherAllService = true;
        }

        public bool IsAllowGoogleAdsence { get; set; }
        public bool IsAllowGoogleAnalytics { get; set; }
        public bool IsAllowMediaAdsence { get; set; }
        public bool IsAllowOtherAllService { get; set; }
    }
}