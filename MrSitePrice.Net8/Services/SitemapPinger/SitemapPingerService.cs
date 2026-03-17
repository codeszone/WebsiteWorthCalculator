using Microsoft.AspNetCore.Mvc;
using MrSitePrice.Net8.Constants;
using MrSitePrice.Net8.Services.Logging;

namespace MrSitePrice.Net8.Services.SitemapPinger
{
    public interface ISitemapPingerService
    {
        Task PingSearchEngines();
    }

    public class SitemapPingerService : ISitemapPingerService
    {
        private static readonly string[] SitemapPingLocations = new string[]
        {
            "https://www.google.com/ping?sitemap=",
            "http://www.bing.com/ping?sitemap="
        };

        private readonly HttpClient _httpClient;
        private readonly ILoggingService _loggingService;
        private readonly IUrlHelper _urlHelper;

        public SitemapPingerService(ILoggingService loggingService, IUrlHelper urlHelper)
        {
            _loggingService = loggingService;
            _urlHelper = urlHelper;
            _httpClient = new HttpClient();
        }

        public async Task PingSearchEngines()
        {
            // Simple logic for pinging
            foreach (string sitemapPingLocation in SitemapPingLocations)
            {
                // Encoded URL should be here
                // string url = sitemapPingLocation + _urlHelper.RouteUrl(HomeControllerRoute.GetSitemapXml);
                // await _httpClient.GetAsync(url);
            }
            await Task.CompletedTask;
        }
    }
}