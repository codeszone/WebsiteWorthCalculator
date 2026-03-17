namespace MrSitePrice.Net8.Models
{
    public class MetaTagsData
    {
        public string? Title { get; set; }
        public string? Keyword { get; set; }
        public string? Description { get; set; }
        public string? Charset { get; set; }
        public string? ViewPort { get; set; }
        public string? DublinCore { get; set; }
        public string? OgMetaProperties { get; set; }
        public string? MetaProperties { get; set; }
        public string? MetaName { get; set; }
        public string? CompleteHtml { get; set; }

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

        public string? GoogleAdsenseId { get; set; }
        public string? GoogleAnalyticsId { get; set; }
    }
}