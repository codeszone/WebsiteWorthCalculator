using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Text.RegularExpressions;
using mrsiteprice.DataAccess;

namespace mrsiteprice.UtillityLibrary
{
    public class Social
    {
        private string fbUrl = "http://graph.facebook.com/?fields=og_object%7Blikes.summary(true).limit(0)%7D,share&id={0}";
        private string twUrl = "http://urls.api.twitter.com/1/urls/count.json?url={0}";
        private string piUrl = "http://api.pinterest.com/v1/urls/count.json?url={0}";
        private string gpUrl = "https://clients6.google.com/rpc??key=AIzaSyATF9jIcCfx6Wm2TO20Ht4-B3-X4zyt2pI";
        private string deUrl = "http://feeds.delicious.com/v2/json/urlinfo/data?url={0}";
        private string stUrl = "http://www.stumbleupon.com/services/1.01/badge.getinfo?url={0}";
        private string liUrl = "https://www.linkedin.com/countserv/count/share?url={0}&format=json";
        private string commanUrl = "https://count.donreach.com/?url={0}&providers=all";

        public SocialSignal commanSocialSignal(string url, string IP_Address, string Exep_Url)
        {
            try
            {
                string jsonString = new System.Net.WebClient().DownloadString(string.Format(commanUrl, url));
                SocialSignal json = JsonConvert.DeserializeObject<SocialSignal>(jsonString);
                return json;
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "mrsiteprice.UtillityLibrary Social facebook");
            }
            return null;
        }

        public Int64 gplus(string url, string IP_Address, string Exep_Url)
        {
            Int64 count = 0;
            try
            {
                string postData = @"[{""method"":""pos.plusones.get"",""id"":""p"",""params"":{""nolog"":true,""id"":""" + url + @""",""source"":""widget"",""userId"":""@viewer"",""groupId"":""@self""},""jsonrpc"":""2.0"",""key"":""p"",""apiVersion"":""v1""}]";
                System.Net.HttpWebRequest request = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(gpUrl);
                request.Method = "POST";
                request.ContentType = "application/json-rpc";
                request.ContentLength = postData.Length;
                System.IO.Stream writeStream = request.GetRequestStream();
                UTF8Encoding encoding = new UTF8Encoding();
                byte[] bytes = encoding.GetBytes(postData);
                writeStream.Write(bytes, 0, bytes.Length);
                writeStream.Close();
                System.Net.HttpWebResponse response = (System.Net.HttpWebResponse)request.GetResponse();
                System.IO.Stream responseStream = response.GetResponseStream();
                System.IO.StreamReader readStream = new System.IO.StreamReader(responseStream, Encoding.UTF8);
                string jsonString = readStream.ReadToEnd();
                readStream.Close();
                responseStream.Close();
                response.Close();
                dynamic json = JsonConvert.DeserializeObject(jsonString);
                count = Int32.Parse(json[0]["result"]["metadata"]["globalCounts"]["count"].ToString().Replace(".0", ""));
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "mrsiteprice.UtillityLibrary Social gplus");
            }
            return count;
        }
        public Int64 facebook(string url, string IP_Address, string Exep_Url)
        {
            Int64 count = 0;
            try
            {
                string jsonString = new System.Net.WebClient().DownloadString(string.Format(fbUrl, url));
                dynamic json = JsonConvert.DeserializeObject(jsonString);
                count = json.share.share_count;
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "mrsiteprice.UtillityLibrary Social facebook");
            }
            return count;
        }
        public Int64 stumbleupon(string url, string IP_Address, string Exep_Url)
        {
            Int64 count = 0;
            try
            {
                string jsonString = new System.Net.WebClient().DownloadString(string.Format(stUrl, url));
                dynamic json = JsonConvert.DeserializeObject(jsonString);
                if (Convert.ToBoolean(json.result.in_index))
                {
                    count = json.result.views;
                }
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "mrsiteprice.UtillityLibrary Social stumbleupon");
            }
            return count;
        }
        public Int64 pinterest(string url, string IP_Address, string Exep_Url)
        {
            Int64 count = 0;
            try
            {
                string jsonString = new System.Net.WebClient().DownloadString(string.Format(piUrl, url));

                string tmp = Regex.Match(jsonString, @"\d+").Value;
                Int64.TryParse(tmp, out count);
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "mrsiteprice.UtillityLibrary Social pinterest");
            }
            return count;
        }
        //Have to work
        public Int64 linkedin(string url, string IP_Address, string Exep_Url)
        {
            int count = 0;
            try
            {
                string jsonString = new System.Net.WebClient().DownloadString(string.Format(liUrl, url));
                dynamic json = JsonConvert.DeserializeObject(jsonString);
                count = json.count;
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "mrsiteprice.UtillityLibrary Social linkedin");
            }
            return count;
        }
        //Have to work
        public Int64 delicious(string url, string IP_Address, string Exep_Url)
        {
            Int64 count = 0;
            try
            {
                string jsonString = new System.Net.WebClient().DownloadString(string.Format(deUrl, url));
                dynamic json = JsonConvert.DeserializeObject(jsonString);
                if (Convert.ToBoolean(json.result.in_index))
                {
                    count = json.result.views;
                }
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "mrsiteprice.UtillityLibrary Social delicious");
            }
            return count;
        }
        //Have to work
        public Int64 twitter(string url, string IP_Address, string Exep_Url)
        {
            Int64 count = 0;
            try
            {
                string jsonString = new System.Net.WebClient().DownloadString(string.Format(twUrl, url));
                dynamic json = JsonConvert.DeserializeObject(jsonString);
                count = json.count;
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "mrsiteprice.UtillityLibrary Social twitter");
            }
            return count;
        }
    }

    public class SocialSignal
    {
        public string url { get; set; }
        public int total { get; set; }
        public shares shares { get; set; }
    }

    public class shares
    {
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
    }
}

