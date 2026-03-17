namespace mrsiteprice.Services
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Boilerplate.Web.Mvc;
    using Boilerplate.Web.Mvc.Sitemap;
    using Constants;
    using DataAccess;

    public class SitemapService : SitemapGenerator, ISitemapService
    {
        #region Fields

        private readonly ICacheService cacheService;
        private readonly ILoggingService loggingService;
        private readonly UrlHelper urlHelper;
        private SeoMainService _SeoMainService = new SeoMainService();
        #endregion

        #region Constructors
        public SitemapService(ICacheService cacheService,ILoggingService loggingService,UrlHelper urlHelper)
        {
            this.cacheService = cacheService;
            this.loggingService = loggingService;
            this.urlHelper = urlHelper;
        }
        #endregion

        #region Public Methods

        public string GetSitemapXml(int? index = null)
        {
            List<string> sitemapDocuments = this.cacheService.GetOrAdd(
                CacheSetting.SitemapNodes.Key,
                () =>
                {
                    IReadOnlyCollection<SitemapNode> sitemapNodes = this.GetSitemapNodes();
                    return this.GetSitemapDocuments(sitemapNodes);
                },
                CacheSetting.SitemapNodes.SlidingExpiration);

            if (index.HasValue && ((index < 1) || (index.Value >= sitemapDocuments.Count)))
            {
                return null;
            }
            return sitemapDocuments[index.HasValue ? index.Value : 0];
        }

        #endregion

        #region Protected Methods
        protected virtual IReadOnlyCollection<SitemapNode> GetSitemapNodes()
        {
            List<SitemapNode> nodes = new List<SitemapNode>();
            nodes.Add(new SitemapNode(this.urlHelper.AbsoluteRouteUrl(HomeControllerRoute.GetIndex)));
            nodes.Add(new SitemapNode(this.urlHelper.AbsoluteRouteUrl(HomeControllerRoute.GetAbout)));
            nodes.Add(new SitemapNode(this.urlHelper.AbsoluteRouteUrl(HomeControllerRoute.GetContact)));
            //nodes.Add(new SitemapNode(this.urlHelper.AbsoluteRouteUrl(HomeControllerRoute.GetAdultWebsiteChecker)));
            //nodes.Add(new SitemapNode(this.urlHelper.AbsoluteRouteUrl(HomeControllerRoute.GetWebsiteTrafficEstimator)));
            //nodes.Add(new SitemapNode(this.urlHelper.AbsoluteRouteUrl(HomeControllerRoute.GetSEOChecker)));
            //nodes.Add(new SitemapNode(this.urlHelper.AbsoluteRouteUrl(HomeControllerRoute.GetSEOTools)));
            //nodes.Add(new SitemapNode(this.urlHelper.AbsoluteRouteUrl(HomeControllerRoute.GetAPI)));
            nodes.Add(new SitemapNode(this.urlHelper.AbsoluteRouteUrl(HomeControllerRoute.GetWorthWiseWebsite)));
            nodes.Add(new SitemapNode(this.urlHelper.AbsoluteRouteUrl(HomeControllerRoute.GetMostVisitedWebsite)));
            nodes.Add(new SitemapNode(this.urlHelper.AbsoluteRouteUrl(HomeControllerRoute.GetRecentlyAnalyzeWebsite)));
            nodes.Add(new SitemapNode(this.urlHelper.AbsoluteRouteUrl(HomeControllerRoute.GetAdvertise)));
            nodes.Add(new SitemapNode(this.urlHelper.AbsoluteRouteUrl(HomeControllerRoute.GetLinkUs)));
            nodes.Add(new SitemapNode(this.urlHelper.AbsoluteRouteUrl(HomeControllerRoute.GetFAQ)));
            nodes.Add(new SitemapNode(this.urlHelper.AbsoluteRouteUrl(HomeControllerRoute.GetPrivacyPolicy)));
            nodes.Add(new SitemapNode(this.urlHelper.AbsoluteRouteUrl(HomeControllerRoute.GetDisclaimer)));
            foreach (var item in _SeoMainService.SiteMapAllHostName())
            {
                nodes.Add(new SitemapNode(this.urlHelper.AbsoluteRouteUrl(HomeControllerRoute.GetWebsiteWorth, new { domainUrl = item.Key })));
            }
            return nodes;
        }
        protected override string GetSitemapUrl(int index)
        {
            return this.urlHelper.AbsoluteRouteUrl(HomeControllerRoute.GetSitemapXml).TrimEnd('/') + "?index=" + index;
        }
        protected override void LogWarning(Exception exception)
        {
            this.loggingService.Log(exception);
        }
        #endregion
    }
}