using System;
using System.Net;
using System.Web;
using System.Linq;
using mrsiteprice.Model;
using mrsiteprice.DataAccess;
using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace mrsiteprice.UtillityLibrary
{
    public class PageSpeedCalculator
    {
        private string gPageSpeedUrl = "https://www.googleapis.com/pagespeedonline/v1/runPagespeed?url={0}&key=AIzaSyATF9jIcCfx6Wm2TO20Ht4-B3-X4zyt2pI";

        public GooglePageSpeed Google(String HostName,string IP_Address, string Exep_Url)
        {
            try
            {
                var homeValue = new WebClient().DownloadString(String.Format(gPageSpeedUrl, HostName));
                var javaScriptSerializer = new JavaScriptSerializer();
                return javaScriptSerializer.Deserialize<GooglePageSpeed>(homeValue);
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB(IP_Address, Exep_Url,ex, "mrsiteprice.UtillityLibrary PageSpeedCalculator Google");
                return null;
            }
        }
    }

    public class GooglePageSpeed
    {
        public string kind { get; set; }
        public string id { get; set; }
        public int responseCode { get; set; }
        public string title { get; set; }
        public int score { get; set; }
        public PageStats pageStats { get; set; }
    }

    public class PageStats
    {
        public int numberResources { get; set; }
        public int numberHosts { get; set; }
        public double totalRequestBytes { get; set; }
        public int numberStaticResources { get; set; }
        public double htmlResponseBytes { get; set; }
        public double cssResponseBytes { get; set; }
        public double imageResponseBytes { get; set; }
        public double javascriptResponseBytes { get; set; }
        public int numberJsResources { get; set; }
        public int numberCssResources { get; set; }
    }
}