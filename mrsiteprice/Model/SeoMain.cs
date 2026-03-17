using mrsiteprice.UtillityLibrary;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using mrsiteprice.Website.UtillityLibrary;

namespace mrsiteprice.Model
{
    public class SeoMain
    {
        public string Extension { get; set; }
        public string HostName { get; set; }
        public string ProtocolWWWURL { get; set; }
        public string IPAddress { get; set; }
        public MetaTagsData MetaTags { get; set; }
        public WhoisData whois { get; set; }
        public Alexa alexa { get; set; }
        public Int64 GooglePageRank { get; set; }
        public GooglePageSpeed GooglePageSpeed { get; set; }
        public string GoogleIndex { get; set; }
        public Int64 GoogleBackLinks { get; set; }
        public string BingIndex { get; set; }
        public string WebsiteImage { get; set; }
        public bool IsNoImage { get; set; }
        public string WorthPriceImage { get; set; }
        public Int64 buffer { get; set; }
        public Int64 facebook { get; set; }
        public Int64 google { get; set; }
        public Int64 hackernews { get; set; }
        public Int64 hatena { get; set; }
        public Int64 linkedin { get; set; }
        public Int64 mailru { get; set; }
        public Int64 odnoklassniki { get; set; }
        public Int64 pinterest { get; set; }
        public Int64 pocket { get; set; }
        public Int64 reddit { get; set; }
        public Int64 scoopit { get; set; }
        public Int64 stumbleupon { get; set; }
        public Int64 twitter { get; set; }
        public Int64 vk { get; set; }
        public Int64 weibo { get; set; }
        public Int64 xing { get; set; }
        public double WebsitePrRate { get; set; }
        public double WebsitePrice { get; set; }
        public string WebsitePriceShort { get; set; }
        public string SiteAdviceGoogle { get; set; }
        public string SiteAdviceMcafee { get; set; }
        public string SiteAdviceMcafeeCategory { get; set; }
        public string SiteAdviceAvg { get; set; }
        public string SiteAdviceNorton { get; set; }
        public string SiteAdviceMyWot { get; set; }
        public List<string> PortScan { get; set; }
        public List<string> TraceRoute { get; set; }
        public List<string> PingInfo { get; set; }
        public List<string> HeadersAnalysis { get; set; }
        public LocationData WebsiteHostLocation { get; set; }
        public string MetaDescription { get; set; }
        public string Description { get; set; }
        public EstimatorUniqueData EstimatorUniqueData { get; set; }
        public string LastUpdateDate { get; set; }
        public bool EligibleForUpdate { get; set; }
        public WhoisCustomData WhoisCustomData { get; set; }
        public bool IsActive { get; set; }

    }
    public class WhoisCustomData
    {
        public string domainRegistrationDate { get; set; }
        public domainAge domainAge { get; set; }
        public string RegiEmail { get; set; }
        public string RegiName { get; set; }
        public string RegiMobile { get; set; }
        public string RegiRegistrant { get; set; }
        public string RegiStreet { get; set; }
        public string RegiCity { get; set; }
        public string RegiState { get; set; }
        public string RegiPostalCode { get; set; }
        public string RegiAddress { get; set; }
        public string RegiOrganization { get; set; }
        public string RegiCountry { get; set; }
    }
    public class AlexaScrapData
    {
        public string TrafficRanksGlobal { get; set; }
        public string TrafficRanksCountry { get; set; }
        public string TrafficRanksImage { get; set; }
        public string BounceRate { get; set; }
        public string DailyPageviewsPerVisitor { get; set; }
        public string DailyTimeOnSite { get; set; }
        public string TotalBackLinking { get; set; }
    }
}