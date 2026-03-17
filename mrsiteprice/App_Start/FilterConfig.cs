namespace mrsiteprice
{
    using System.Web.Mvc;
    using System.Web.Routing;
    using Boilerplate.Web.Mvc.Filters;
    using mrsiteprice.Constants;
    using NWebsec.Mvc.HttpHeaders;
    using NWebsec.Mvc.HttpHeaders.Csp;

    public static class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            AddSearchEngineOptimizationFilters(filters);
            AddSecurityFilters(filters);
            //AddContentSecurityPolicyFilters(filters);
        }

        private static void AddSearchEngineOptimizationFilters(GlobalFilterCollection filters)
        {
            filters.Add(new RedirectToCanonicalUrlAttribute(
                RouteTable.Routes.AppendTrailingSlash,
                RouteTable.Routes.LowercaseUrls));
        }

        private static void AddSecurityFilters(GlobalFilterCollection filters)
        {
            filters.Add(new XContentTypeOptionsAttribute());
            filters.Add(new XDownloadOptionsAttribute());
            filters.Add(
                new XFrameOptionsAttribute()
                {
                    Policy = XFrameOptionsPolicy.Deny
                });
        }

        private static void AddContentSecurityPolicyFilters(GlobalFilterCollection filters)
        {
            filters.Add(new CspAttribute());
            filters.Add(new CspReportUriAttribute() { EnableBuiltinHandler = true });
            filters.Add(
                new CspDefaultSrcAttribute()
                {
                    None = true,
                });
            filters.Add(
                new CspBaseUriAttribute()
                {
                    Self = false
                });
            filters.Add(
                new CspChildSrcAttribute()
                {
                    Self = false
                });
            filters.Add(
                new CspConnectSrcAttribute()
                {
#if DEBUG
                    CustomSources = string.Join(" ", "localhost:*", "ws://localhost:*"),
#else
                    // Allow AJAX and Web Sockets to example.com.
                    // CustomSources = "*.example.com",
#endif
                    Self = true
                });
            filters.Add(
                new CspFontSrcAttribute()
                {
                    CustomSources = string.Join(
                        " ",
                        ContentDeliveryNetwork.MaxCdn.Domain),
                    Self = true
                });
            filters.Add(
                new CspFormActionAttribute()
                {
                    Self = true
                });
            filters.Add(
                new CspFrameSrcAttribute()
                {
                    Self = false
                });
            filters.Add(
                new CspFrameAncestorsAttribute()
                {
                    Self = false
                });
            filters.Add(
                new CspImgSrcAttribute()
                {
#if DEBUG
                    CustomSources = "data:",
#else
                    // Allow images from example.com.
                    // CustomSources = "*.example.com",
#endif
                    Self = true,
                });
            filters.Add(
                new CspScriptSrcAttribute()
                {
                    CustomSources = string.Join(
                        " ",
#if DEBUG
 "localhost:*",
#endif
 ContentDeliveryNetwork.Google.Domain,
                        ContentDeliveryNetwork.Microsoft.Domain),
                    Self = true,
                });
            filters.Add(
                new CspMediaSrcAttribute()
                {
                    Self = false
                });
            filters.Add(
                new CspObjectSrcAttribute()
                {
                    Self = false
                });
            filters.Add(
                new CspStyleSrcAttribute()
                {
                    CustomSources = string.Join(
                        " ",
                        ContentDeliveryNetwork.MaxCdn.Domain),
                    Self = true,
                    UnsafeInline = true
                });
        }
    }
}
