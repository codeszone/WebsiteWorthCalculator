using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using mrsiteprice.DataAccess;

namespace mrsiteprice.UtillityLibrary
{
    public class MetaTags
    {
        public MetaTagsData MetaTagsData { get; set; }
        private HtmlDocument html;

        public MetaTags(string domain)
        {
            string NonProtocolURL = CommanUtilities.RemoveProtocol(domain);
            string ProtocolWWWURL = CommanUtilities.AddProtocol("www." + NonProtocolURL);

            html = new HtmlDocument();
            MetaTagsData _MetaTagsData = new MetaTagsData();
            //html.LoadHtml(new WebClient { Encoding = System.Text.Encoding.UTF8 }.DownloadString(ProtocolWWWURL));
            html.LoadHtml(CommanUtilities.DownloadString(domain));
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
            MetaTagsData = _MetaTagsData;
        }
        private string getTitle(HtmlDocument html)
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
                return "";
            }
        }
        private string getDescription(HtmlDocument html)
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
                return "";
            }
        }
        private string getKeywords(HtmlDocument html)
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
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag getKeywords");
                return "";
            }
        }
        private string getCharset(HtmlDocument html)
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
        private string getViewPort(HtmlDocument html)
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
        private string getDublinCore(HtmlDocument html)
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
        private string getOgMetaProperties(HtmlDocument html)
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
        private string getMetaProperties(HtmlDocument html)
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
        private string getMetaName(HtmlDocument html)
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
        private string getCompleteHtml(HtmlDocument html)
        {
            try
            {
                return html.DocumentNode.OuterHtml;
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag getCompleteHtml");
                return "";
            }
        }
        private int totalH1(HtmlDocument html)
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
        private int totalH2(HtmlDocument html)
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
        private int totalH3(HtmlDocument html)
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
        private int totalH4(HtmlDocument html)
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
        private int totalH5(HtmlDocument html)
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
        private int totalH6(HtmlDocument html)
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
        private int totalImg(HtmlDocument html)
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
        private int totalIframe(HtmlDocument html)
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
        private int TotalNoFollowLinks(HtmlDocument html)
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
        private int TotalInternalLinks(HtmlDocument html, string domain)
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
        private int TotalExternalLinks(HtmlDocument html, string domain)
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
        private string getGoogleAdsenseId(HtmlDocument html)
        {
            try
            {
                if (html.DocumentNode.SelectSingleNode("//meta[@name='title']") != null)
                {
                    return html.DocumentNode.SelectSingleNode("//meta[@name='title']").Attributes["content"].Value;
                }
                else if (html.DocumentNode.SelectSingleNode("//title") != null)
                {
                    return html.DocumentNode.SelectSingleNode("//title").InnerText;
                }
                else
                {
                    return "NA";
                }
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag getGoogleAdsenseId");
                return "";
            }
        }
        private string getGoogleAnalyticsId(HtmlDocument html)
        {
            try
            {
                if (html.DocumentNode.SelectSingleNode("//meta[@name='title']") != null)
                {
                    return html.DocumentNode.SelectSingleNode("//meta[@name='title']").Attributes["content"].Value;
                }
                else if (html.DocumentNode.SelectSingleNode("//title") != null)
                {
                    return html.DocumentNode.SelectSingleNode("//title").InnerText;
                }
                else
                {
                    return "NA";
                }
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "MetaTag getGoogleAnalyticsId");
                return "";
            }
        }
    }

    public class MetaTagsData
    {
        public string Title { get; set; }
        public string Keyword { get; set; }
        public string Description { get; set; }
        public string Charset { get; set; }
        public string ViewPort { get; set; }
        public string DublinCore { get; set; }
        public string OgMetaProperties { get; set; }
        public string MetaProperties { get; set; }
        public string MetaName { get; set; }
        public string CompleteHtml { get; set; }

        public int TotalH1 { get; set; }
        public int TotalH2 { get; set; }
        public int TotalH3 { get; set; }
        public int TotalH4 { get; set; }
        public int TotalH5 { get; set; }
        public int TotalH6 { get; set; }
        public int TotalImg { get; set; }
        public int TotalIframe { get; set; }
        public int TotalInternalLinks { get; set; }
        public int TotalExternalLinks { get; set; }
        public int TotalNoFollowLinks { get; set; }

        public string GoogleAdsenseId { get; set; }
        public string GoogleAnalyticsId { get; set; }
    }

    
}