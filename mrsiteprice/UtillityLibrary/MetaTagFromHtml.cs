using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using mrsiteprice.DataAccess;
using mrsiteprice.UtillityLibrary;
using System.Threading;
using System.Windows.Forms;

namespace mrsiteprice.Website.UtillityLibrary
{
    public class MetaTagFromHtml
    {
        public MetaTagsDataHtml MetaTagsDataHtml { get; set; }
        private HtmlAgilityPack.HtmlDocument html; public string docHtml = ""; string WithProtocolUrl = "";

        public MetaTagFromHtml(string Html, string domain, string UsedToolForHtml)
        {
            html = new HtmlAgilityPack.HtmlDocument();
            html.LoadHtml(Html);
            DNSRestiction _DNSRestiction = IsRightFromOpenDNS(html, UsedToolForHtml);
            MetaTagsDataHtml _MetaTagsDataHtml = new MetaTagsDataHtml();
            _MetaTagsDataHtml.IsResticted = _DNSRestiction.IsResticted;
            _MetaTagsDataHtml.RestictionText = _DNSRestiction.RestictionText;

            if (!_DNSRestiction.IsResticted)
            {
                MetaTagsData _MetaTagsData = new MetaTagsData();
                _MetaTagsData.Title = getTitle(html);
                _MetaTagsData.Description = getDescription(html);
                _MetaTagsData.Keyword = getKeywords(html);
                _MetaTagsData.Charset = getCharset(html);
                _MetaTagsData.ViewPort = getViewPort(html);
                _MetaTagsData.DublinCore = getDublinCore(html);
                _MetaTagsData.OgMetaProperties = getOgMetaProperties(html);
                _MetaTagsData.MetaProperties = getMetaProperties(html);
                _MetaTagsData.MetaName = getMetaName(html);
                _MetaTagsData.CompleteHtml = getCompleteHtml(html);
                _MetaTagsData.TotalH1 = totalH1(html);
                _MetaTagsData.TotalH2 = totalH2(html);
                _MetaTagsData.TotalH3 = totalH3(html);
                _MetaTagsData.TotalH4 = totalH4(html);
                _MetaTagsData.TotalH5 = totalH5(html);
                _MetaTagsData.TotalH6 = totalH6(html);
                _MetaTagsData.TotalImg = totalImg(html);
                _MetaTagsData.TotalIframe = totalIframe(html);
                _MetaTagsData.TotalExternalLinks = TotalExternalLinks(html, domain);
                _MetaTagsData.TotalInternalLinks = TotalInternalLinks(html, domain);
                _MetaTagsData.TotalNoFollowLinks = TotalNoFollowLinks(html);
                _MetaTagsData.GoogleAdsenseId = getGoogleAdsenseId(html);
                _MetaTagsData.GoogleAnalyticsId = getGoogleAnalyticsId(html);
                _MetaTagsDataHtml.MetaTagsData = _MetaTagsData;
                MetaTagsDataHtml = _MetaTagsDataHtml;
            }
            else
            {
                _MetaTagsDataHtml.MetaTagsData = null;
                MetaTagsDataHtml = _MetaTagsDataHtml;
            }
        }

        protected String GetHtml()
        {
            Thread thread = new Thread(new ThreadStart(GetHtmlWorker));
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
            return docHtml;
        }

        protected void GetHtmlWorker()
        {
            using (WebBrowser browser = new WebBrowser())
            {
                browser.ScriptErrorsSuppressed = true;
                browser.Navigate(WithProtocolUrl);
                while (browser.ReadyState != WebBrowserReadyState.Complete)
                    System.Windows.Forms.Application.DoEvents();
                docHtml = browser.DocumentText;
            }
        }

        private DNSRestiction IsRightFromOpenDNS(HtmlAgilityPack.HtmlDocument html, string UsedToolForHtml)
        {
            DNSRestiction _DNSRestiction = new DNSRestiction();
            try
            {
                if (UsedToolForHtml.Trim() == "Web Browser")
                {
                    if (html.DocumentNode.OuterHtml.Contains("'blocked_domain',"))
                    {
                        if (html.DocumentNode.SelectSingleNode("//iframe") != null)
                        {
                            string OpenDnsUrl = System.Net.WebUtility.HtmlDecode("https://block.opendns.com" + html.DocumentNode.SelectSingleNode("//iframe").Attributes["src"].Value.Replace("main", "controller.php"));
                            WithProtocolUrl = OpenDnsUrl;
                            HtmlAgilityPack.HtmlDocument htmlOpenDns = new HtmlAgilityPack.HtmlDocument();
                            htmlOpenDns.LoadHtml(GetHtml());
                            if (htmlOpenDns.DocumentNode.SelectSingleNode("//div[@class='categorized']") != null)
                            {
                                _DNSRestiction.RestictionText = htmlOpenDns.DocumentNode.SelectSingleNode("//div[@class='categorized']").ChildNodes[1].ChildNodes[1].InnerText.Trim();
                            }
                        }
                        _DNSRestiction.IsResticted = true;
                    }
                    else
                    {
                        _DNSRestiction.IsResticted = false;
                        _DNSRestiction.RestictionText = "";
                    }
                }
                else if (UsedToolForHtml.Trim() == "Phantom js")
                {
                    if (html.DocumentNode.OuterHtml.Contains("https://block.opendns.com/?url="))
                    {
                        _DNSRestiction.IsResticted = true;
                        _DNSRestiction.RestictionText = "";
                    }
                    else
                    {
                        _DNSRestiction.IsResticted = false;
                        _DNSRestiction.RestictionText = "";
                    }
                }
                else
                {
                    if (html.DocumentNode.OuterHtml.Contains("block.opendns.com"))
                    {
                        _DNSRestiction.IsResticted = true;
                        _DNSRestiction.RestictionText = "";
                    }
                    else
                    {
                        _DNSRestiction.IsResticted = false;
                        _DNSRestiction.RestictionText = "";
                    }
                }
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag getTitle");
                return null;
            }
            return _DNSRestiction;
        }

        private string getTitle(HtmlAgilityPack.HtmlDocument html)
        {
            try
            {
                if (html.DocumentNode.SelectSingleNode("//meta[@name='title']") != null)
                {
                    if (!CommanUtilities.ContainsUnicodeCharacter(html.DocumentNode.SelectSingleNode("//meta[@name='title']").Attributes["content"].Value))
                    {
                        return html.DocumentNode.SelectSingleNode("//meta[@name='title']").Attributes["content"].Value;
                    }
                    else
                    {
                        return "NA";
                    }
                }
                else if (html.DocumentNode.SelectSingleNode("//title") != null)
                {
                    if (!CommanUtilities.ContainsUnicodeCharacter(html.DocumentNode.SelectSingleNode("//title").InnerText))
                    {
                        return html.DocumentNode.SelectSingleNode("//title").InnerText;
                    }
                    else
                    {
                        return "NA";
                    }
                }
                else
                {
                    return "NA";
                }
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag getTitle");
                return "NA";
            }
        }

        private string getDescription(HtmlAgilityPack.HtmlDocument html)
        {
            try
            {
                if (html.DocumentNode.SelectSingleNode("//meta[@name='description']") != null)
                {
                    if (!CommanUtilities.ContainsUnicodeCharacter(html.DocumentNode.SelectSingleNode("//meta[@name='description']").Attributes["content"].Value))
                    {
                        return html.DocumentNode.SelectSingleNode("//meta[@name='description']").Attributes["content"].Value;
                    }
                    else
                    {
                        return "NA";
                    }
                }
                else
                {
                    return "NA";
                }
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag getDescription");
                return "NA";
            }
        }

        private string getKeywords(HtmlAgilityPack.HtmlDocument html)
        {
            try
            {
                if (html.DocumentNode.SelectSingleNode("//meta[@name='keywords']") != null)
                {
                    if (!CommanUtilities.ContainsUnicodeCharacter(html.DocumentNode.SelectSingleNode("//meta[@name='keywords']").Attributes["content"].Value))
                    {
                        return html.DocumentNode.SelectSingleNode("//meta[@name='keywords']").Attributes["content"].Value;
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    return "";
                }
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag getKeywords");
                return "";
            }
        }

        private string getCharset(HtmlAgilityPack.HtmlDocument html)
        {
            try
            {
                if (html.DocumentNode.SelectSingleNode("//meta[@charset]") != null)
                {
                    if (!CommanUtilities.ContainsUnicodeCharacter(html.DocumentNode.SelectSingleNode("//meta[@charset]").Attributes["charset"].Value))
                    {
                        return html.DocumentNode.SelectSingleNode("//meta[@charset]").Attributes["charset"].Value;
                    }
                    else
                    {
                        return "NA";
                    }
                }
                else
                {
                    return "NA";
                }
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag getCharset");
                return "";
            }
        }

        private string getViewPort(HtmlAgilityPack.HtmlDocument html)
        {
            try
            {
                if (html.DocumentNode.SelectSingleNode("//meta[@name='viewport']") != null)
                {
                    if (!CommanUtilities.ContainsUnicodeCharacter(html.DocumentNode.SelectSingleNode("//meta[@name='viewport']").Attributes["content"].Value))
                    {
                        return html.DocumentNode.SelectSingleNode("//meta[@name='viewport']").Attributes["content"].Value;
                    }
                    else
                    {
                        return "NA";
                    }
                }
                else
                {
                    return "NA";
                }
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag getViewPort");
                return "";
            }
        }

        private string getDublinCore(HtmlAgilityPack.HtmlDocument html)
        {
            try
            {
                return "";
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag getDublinCore");
                return "";
            }
        }

        private string getOgMetaProperties(HtmlAgilityPack.HtmlDocument html)
        {
            try
            {
                string str = "";
                if (html.DocumentNode.SelectSingleNode("//meta[@property='og:title']") != null)
                {
                    if (!CommanUtilities.ContainsUnicodeCharacter(html.DocumentNode.SelectSingleNode("//meta[@property='og:title']").Attributes["content"].Value))
                    {
                        str += "og:title##" + html.DocumentNode.SelectSingleNode("//meta[@property='og:title']").Attributes["content"].Value + "###";
                    }
                }
                if (html.DocumentNode.SelectSingleNode("//meta[@property='og:url']") != null)
                {
                    if (!CommanUtilities.ContainsUnicodeCharacter(html.DocumentNode.SelectSingleNode("//meta[@property='og:url']").Attributes["content"].Value))
                    {
                        str += "og:url##" + html.DocumentNode.SelectSingleNode("//meta[@property='og:url']").Attributes["content"].Value + "###";
                    }
                }
                if (html.DocumentNode.SelectSingleNode("//meta[@property='og:image']") != null)
                {
                    if (!CommanUtilities.ContainsUnicodeCharacter(html.DocumentNode.SelectSingleNode("//meta[@property='og:image']").Attributes["content"].Value))
                    {
                        str += "og:image##" + html.DocumentNode.SelectSingleNode("//meta[@property='og:image']").Attributes["content"].Value + "###";
                    }
                }
                if (html.DocumentNode.SelectSingleNode("//meta[@property='og:image:type']") != null)
                {
                    if (!CommanUtilities.ContainsUnicodeCharacter(html.DocumentNode.SelectSingleNode("//meta[@property='og:image:type']").Attributes["content"].Value))
                    {
                        str += "og:image:type##" + html.DocumentNode.SelectSingleNode("//meta[@property='og:image:type']").Attributes["content"].Value + "###";
                    }
                }
                if (html.DocumentNode.SelectSingleNode("//meta[@property='og:image:width']") != null)
                {
                    if (!CommanUtilities.ContainsUnicodeCharacter(html.DocumentNode.SelectSingleNode("//meta[@property='og:image:width']").Attributes["content"].Value))
                    {
                        str += "og:image:width##" + html.DocumentNode.SelectSingleNode("//meta[@property='og:image:width']").Attributes["content"].Value + "###";
                    }
                }
                if (html.DocumentNode.SelectSingleNode("//meta[@property='og:image:height']") != null)
                {
                    if (!CommanUtilities.ContainsUnicodeCharacter(html.DocumentNode.SelectSingleNode("//meta[@property='og:image:height']").Attributes["content"].Value))
                    {
                        str += "og:image:height##" + html.DocumentNode.SelectSingleNode("//meta[@property='og:image:height']").Attributes["content"].Value + "###";
                    }
                }
                return str;
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag getOgMetaProperties");
                return "";
            }
        }

        private string getMetaProperties(HtmlAgilityPack.HtmlDocument html)
        {
            try
            {
                return "";
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag getMetaProperties");
                return "";
            }
        }

        private string getMetaName(HtmlAgilityPack.HtmlDocument html)
        {
            try
            {
                return "";
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag getMetaName");
                return "";
            }
        }

        private string getCompleteHtml(HtmlAgilityPack.HtmlDocument html)
        {
            try
            {
                if (!CommanUtilities.ContainsUnicodeCharacter(html.DocumentNode.OuterHtml))
                {
                    return html.DocumentNode.OuterHtml;
                }
                else
                {
                    return "";
                }
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag getCompleteHtml");
                return "";
            }
        }

        private int totalH1(HtmlAgilityPack.HtmlDocument html)
        {
            try
            {
                if (html.DocumentNode.SelectNodes("//h1") != null)
                {
                    return html.DocumentNode.SelectNodes("//h1").Count;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag totalH1");
                return 0;
            }
        }

        private int totalH2(HtmlAgilityPack.HtmlDocument html)
        {
            try
            {
                if (html.DocumentNode.SelectNodes("//h2") != null)
                {
                    return html.DocumentNode.SelectNodes("//h2").Count;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag totalH2");
                return 0;
            }
        }

        private int totalH3(HtmlAgilityPack.HtmlDocument html)
        {
            try
            {
                if (html.DocumentNode.SelectNodes("//h3") != null)
                {
                    return html.DocumentNode.SelectNodes("//h3").Count;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag totalH3");
                return 0;
            }
        }

        private int totalH4(HtmlAgilityPack.HtmlDocument html)
        {
            try
            {
                if (html.DocumentNode.SelectNodes("//h4") != null)
                {
                    return html.DocumentNode.SelectNodes("//h4").Count;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag totalH4");
                return 0;
            }
        }

        private int totalH5(HtmlAgilityPack.HtmlDocument html)
        {
            try
            {
                if (html.DocumentNode.SelectNodes("//h5") != null)
                {
                    return html.DocumentNode.SelectNodes("//h5").Count;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag totalH5");
                return 0;
            }
        }

        private int totalH6(HtmlAgilityPack.HtmlDocument html)
        {
            try
            {
                if (html.DocumentNode.SelectNodes("//h6") != null)
                {
                    return html.DocumentNode.SelectNodes("//h6").Count;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag totalH6");
                return 0;
            }
        }

        private int totalImg(HtmlAgilityPack.HtmlDocument html)
        {
            try
            {
                if (html.DocumentNode.SelectNodes("//img") != null)
                {
                    return html.DocumentNode.SelectNodes("//img").Count;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag totalImg");
                return 0;
            }
        }

        private int totalIframe(HtmlAgilityPack.HtmlDocument html)
        {
            try
            {
                if (html.DocumentNode.SelectNodes("//ifram") != null)
                {
                    return html.DocumentNode.SelectNodes("//ifram").Count;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag totalIframe");
                return 0;
            }
        }

        private int TotalNoFollowLinks(HtmlAgilityPack.HtmlDocument html)
        {
            List<string> links = new List<string>();
            var AnchorLinks = html.DocumentNode.SelectNodes("//a[@rel]");
            if (AnchorLinks != null)
            {
                foreach (HtmlNode link in AnchorLinks)
                {
                    if (link.Attributes["rel"].Value.ToLower() == "nofollow")
                    {
                        if (link.Attributes["href"] != null)
                        {
                            links.Add(link.Attributes["href"].Value);
                        }
                    }
                }
            }
            return links.Count();
        }

        private Boolean checklinkifinternal(String link, string UrlName)
        {
            Boolean isinternal = false;
            UrlName = CommanUtilities.RemoveProtocol(UrlName);
            if (link.IndexOf("http://") == 0 || link.IndexOf("https://") == 0 || link.IndexOf("//www.") == 0 || link.IndexOf("www.") == 0)
            {
                //Then probably external
                if (link.IndexOf("http://" + UrlName) == 0 || link.IndexOf("https://" + UrlName) == 0 || link.IndexOf("http://www." + UrlName) == 0 || link.IndexOf("https://www." + UrlName) == 0 || link.IndexOf("//www." + UrlName) == 0 || link.IndexOf("www." + UrlName) == 0)
                {
                    isinternal = true;
                }
            }
            else
            {
                isinternal = true;
            }

            return isinternal;
        }

        private int TotalInternalLinks(HtmlAgilityPack.HtmlDocument html, string domain)
        {
            try
            {
                List<string> links = new List<string>();
                var Anchorlinks = html.DocumentNode.SelectNodes("//a[@href]");
                if (Anchorlinks != null)
                {
                    foreach (HtmlNode link in Anchorlinks)
                    {
                        if (link.Attributes["href"] != null)
                        {
                            if (checklinkifinternal(link.Attributes["href"].Value, domain))
                            {
                                links.Add(link.Attributes["href"].Value);
                            }
                        }
                    }
                }
                return links.Count();
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag TotalInternalLinks");
                return 0;
            }
        }

        private int TotalExternalLinks(HtmlAgilityPack.HtmlDocument html, string domain)
        {
            try
            {
                List<string> links = new List<string>();
                var Anchorlinks = html.DocumentNode.SelectNodes("//a[@href]");
                if (Anchorlinks != null)
                {
                    foreach (HtmlNode link in Anchorlinks)
                    {
                        if (link.Attributes["href"] != null)
                        {
                            if (!checklinkifinternal(link.Attributes["href"].Value, domain))
                            {
                                links.Add(link.Attributes["href"].Value);
                            }
                        }
                    }
                }
                return links.Count();
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag TotalExternalLinks");
                return 0;
            }
        }

        private string getGoogleAdsenseId(HtmlAgilityPack.HtmlDocument html)
        {
            try
            {
                string Html = html.DocumentNode.OuterHtml;
                if (Html.IndexOf("\"ca-pub-", 0) >= 0)
                {
                    return Html.Substring(Html.IndexOf("ca-pub-", 0), Html.IndexOf("\"", Html.IndexOf("ca-pub-", 0)) - Html.IndexOf("ca-pub-", 0));
                }
                return "";
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag getGoogleAdsenseId");
                return "";
            }
        }

        private string getGoogleAnalyticsId(HtmlAgilityPack.HtmlDocument html)
        {
            try
            {
                foreach (var script in html.DocumentNode.Descendants("script").ToArray())
                {
                    string s = script.InnerText;
                    if (s.Contains("GoogleAnalyticsObject"))
                    {
                        return s.Substring(s.IndexOf("UA-", 0), s.IndexOf("'", s.IndexOf("UA-", 0)) - s.IndexOf("UA-", 0));
                    }
                }
                return "";
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag getGoogleAnalyticsId");
                return "";
            }
        }
    }
    public class MetaTagsDataHtml
    {
        public MetaTagsData MetaTagsData { get; set; }
        public bool IsResticted { get; set; }
        public string RestictionText { get; set; }
    }
    public class DNSRestiction
    {
        public bool IsResticted { get; set; }
        public string RestictionText { get; set; }
    }
}