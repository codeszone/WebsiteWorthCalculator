using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace mrsiteprice.Model
{
    public class WebsiteData
    {        
        public Int64 TotalCalculatesite { get; set; }
        public List<string> TopValuedSite { get; set; }
        public List<string> TopMostVisitedSite { get; set; }
        public List<string> TopSitesByPagerank { get; set; }
        public List<string> TopHostingProvider { get; set; }
    }
}