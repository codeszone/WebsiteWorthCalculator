using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using HtmlAgilityPack;

namespace mrsiteprice.UtillityLibrary
{
    public class Diagnostic
    {
        private static string mcUrl = "http://www.siteadvisor.com/sites/{0}";
        private static string glUrl = "https://www.google.com/transparencyreport/safebrowsing/diagnostic/?hl=en#url={0}";
        private static string norUrl = "http://safeweb.norton.com/report/show?url={0}";
        private static string avgUrl = "http://www.avgthreatlabs.com/website-safety-reports/domain/{0}";
        private static string mywotUrl = "https://www.mywot.com/en/scorecard/{0}";
        //Have to improve
        public static string google(string domain)
        {
            var html = new HtmlDocument();
            html.LoadHtml(new WebClient().DownloadString(String.Format(glUrl,domain)));
            return (html.DocumentNode.OuterHtml.Contains("No unsafe content found")) ? "safe" : "untested";
        }

        public static mcafeeclass mcafee(string domain)
        {
            Dictionary<string, string> state = new Dictionary<string, string>()
            {
                { "siteRed", "caution" },{ "siteGrey", "untested" },{ "siteGreen", "safe" }
            };
            var html = new HtmlDocument();
            html.LoadHtml(new WebClient().DownloadString(String.Format(mcUrl, domain)));
            var className = html.DocumentNode.SelectSingleNode("//div[@id='siteVerdict']").Attributes["class"].Value;
            var WebsiteCategory = html.DocumentNode.SelectSingleNode("//div[@id='siteMeta']").InnerText.Trim().Replace("Website Category:","").Trim();
            mcafeeclass _mcafeeclass = new mcafeeclass();
            _mcafeeclass.state = (string.IsNullOrEmpty(state[className])) ? "untested" : state[className];
            _mcafeeclass.category = WebsiteCategory;
            return _mcafeeclass;            
        }

        public static string avg(string domain)
        {
            Dictionary<string, string> state = new Dictionary<string, string>()
            {
                { "rating green", "safe" },{ "rating yellow", "warning" },{ "rating orange", "warning" },{ "rating red", "caution" },{ "rating grey", "untested" }
            };
            var html = new HtmlDocument();
            html.LoadHtml(new WebClient().DownloadString(String.Format(avgUrl, domain)));
            var className = html.DocumentNode.SelectSingleNode("//div[contains(@class,'rating')]").Attributes["class"].Value;
            return (string.IsNullOrEmpty(state[className])) ? "untested" : state[className];            
        }

        public static string norton(string domain)
        {
            Dictionary<string, string> state = new Dictionary<string, string>()
            {
                { "big_clip icoSafe", "safe" },{ "big_clip icoUntested", "untested" },{ "big_clip icoWarning", "warning" },{ "big_clip icoCaution", "caution" },{ "big_clip icoNSecured", "safe" }
            };
            var html = new HtmlDocument();
            html.LoadHtml(new WebClient().DownloadString(String.Format(norUrl, domain)));
            var className = html.DocumentNode.SelectSingleNode("//img[contains(@class,'big_clip')]").Attributes["class"].Value;
            return (string.IsNullOrEmpty(state[className])) ? "untested" : state[className];            
        }

        public static string mywot(string domain)
        {
            Dictionary<string, string> state = new Dictionary<string, string>()
            {
                { "r1", "safe" },{ "r2", "safe" },{ "r3", "warning" },{ "r4", "may be porn" },{ "r5", "pure porn" },{ "r6", "untested" }
            };
            var html = new HtmlDocument();
            //html.LoadHtml(new WebClient().DownloadString(String.Format(mywotUrl, domain)));
            html.LoadHtml(CommanUtilities.DownloadString(String.Format(mywotUrl, domain)));
            var className = html.DocumentNode.SelectSingleNode("//li[contains(@id,'childsafety')]").Attributes["data-secret"].Value;
            return (string.IsNullOrEmpty(state[className])) ? "untested" : state[className];
        }
    }
    public class mcafeeclass
    {
        public string state { get; set; }
        public string category { get; set; }
    }
}