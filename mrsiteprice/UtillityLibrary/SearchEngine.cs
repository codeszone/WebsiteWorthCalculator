using System;
using System.Net;
using HtmlAgilityPack;
using System.Text.RegularExpressions;

namespace mrsiteprice.UtillityLibrary
{
    public class SearchEngine
    {
        //private string googleBacklinkUrl = "http://www.google.com/search?q=%22http%3a%2f%2f{0}%22+-site%3A{0}&filter=0";
        //private string googleBacklinkUrl = "https://www.google.com/search?q=%22{0}%22";

        private string glUrl = "http://www.google.com/search?q=site:{0}";
        private string biUrl = "http://www.bing.com/search?q=site:{0}";
        private string yaUrl = "http://search.yahoo.com/bin/search?p=site:{0}";
        private string yanUrl = "http://webmaster.yandex.ru/check.xml?hostname={0}";
        private string googleBacklinkUrl = "http://www.google.com/search?q=%22{0}%22+-site%3A{0}&filter=0";
        
        public string google(string domain)
        {
            var html = new HtmlDocument();
            html.LoadHtml(new WebClient().DownloadString(String.Format(glUrl, domain)));
            return Regex.Match(html.DocumentNode.SelectSingleNode("//div[@id='resultStats']").InnerText.ToString().Replace("About", ",").Replace("results", "").Replace(",", ""), @"\d+").Value;
        }
        public Int64 googleBackLinks(string domain)
        {
            var html = new HtmlDocument();
            html.LoadHtml(new WebClient().DownloadString(String.Format(googleBacklinkUrl, domain)));
            string result = Regex.Match(html.DocumentNode.SelectSingleNode("//div[@id='resultStats']").InnerText.ToString().Replace("About", ",").Replace("results", "").Replace(",", ""), @"\d+").Value;
            Int64 num1;
            if (Int64.TryParse(result.Trim(), out num1))
            {
                return num1;
            }
            else
            {
                return 0;
            }            
        }
        public string bing(string domain)
        {
            var html = new HtmlDocument();
            html.LoadHtml(new WebClient().DownloadString(String.Format(biUrl, domain)));
            return Regex.Match(html.DocumentNode.SelectSingleNode("//span[@class='sb_count']").InnerText.ToString().Replace("results", "").Replace(",", ""), @"\d+").Value;
        }
        public string yahoo(string domain)
        {
            var html = new HtmlDocument();
            html.LoadHtml(new WebClient().DownloadString(String.Format(yaUrl, domain)));
            return Regex.Match(html.DocumentNode.SelectSingleNode("//span[@class='sb_count']").InnerText.ToString(), @"\d+").Value;
        }
        public string yandex(string domain)
        {
            var html = new HtmlDocument();
            html.LoadHtml(new WebClient().DownloadString(String.Format(yanUrl, domain)));
            return Regex.Match(html.DocumentNode.SelectSingleNode("//div[@class='header g-line']").InnerText.ToString(), @"\d+").Value;
        }
    }
}