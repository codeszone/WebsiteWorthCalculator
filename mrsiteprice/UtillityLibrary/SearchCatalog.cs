using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using TAlex.SEOStats.Alexa;

namespace mrsiteprice.UtillityLibrary
{
    public class SearchCatalog
    {
        //private string dmUrl = "http://www.dmoz.org/search?q=u:%s";
        //private string alUrl = "http://data.alexa.com/data?cli=10&dat=snbamz&url=%s";
        //private string yahUrl = "http://dir.search.yahoo.com/search?ei=UTF-8&h=c&p=%s";
        //private string yanUrl = "http://yaca.yandex.ru/yca/cat/?text=%s";

        public Alexa Alexa { get; set; }
        public SearchCatalog(string domain)
        {
            Alexa _alexa = new Alexa();
            var statistics = new AlexaStats().GetStats(domain);
            _alexa.ClaimedDate = statistics.ClaimedDate.ToString();
            _alexa.LinksIn = statistics.LinksIn;
            _alexa.RankDelta = statistics.RankDelta;
            _alexa.ReachRank = statistics.ReachRank;
            _alexa.TrafficRank = statistics.TrafficRank;
            Alexa = _alexa;
        }

        public string alexaScrap(string HostNameWithOutHttp)
        {
            var html = new HtmlDocument();
            html.LoadHtml(new WebClient().DownloadString("http://www.alexa.com/siteinfo/" + HostNameWithOutHttp));
            var TrafficImage = html.DocumentNode.SelectSingleNode("//div[@id='rank-rank-rank']").NextSibling.NextSibling;
            var TrafficRanks = html.DocumentNode.SelectNodes("//strong[@class='metrics-data align-vmiddle']");
            //var TrafficRanksGlobal = TrafficRanks
            //if (TrafficImage != null)
            //{
            //    HtmlAttribute obj;
            //    obj = TrafficImage.Attributes["src"];
            //    _AlexaScrapData.TrafficRanksImage = obj.Value;
            //}
            return "";
        }
    }
    public class Alexa
    {
        public string ClaimedDate = string.Empty;
        public int? LinksIn = 0;
        public int? RankDelta = 0;
        public int? ReachRank = 0;
        public int? TrafficRank = 0;
    }
}