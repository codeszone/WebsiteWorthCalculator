namespace mrsiteprice.Services
{
    using System.Globalization;
    using System.Net.Http;
    using System.Threading.Tasks;
    using System.Web.Mvc;

    public class SitemapPingerService : ISitemapPingerService
    {
        #region Fields
        
        private static readonly string[] SitemapPingLocations = new string[]
        {
            "https://www.google.com/ping?sitemap=",
            "http://www.bing.com/ping?sitemap="
        };

        private readonly HttpClient httpClient;
        private readonly ILoggingService loggingService;
        private readonly UrlHelper urlHelper;

        #endregion

        #region Constructors

        public SitemapPingerService(ILoggingService loggingService,UrlHelper urlHelper)
        {
            this.loggingService = loggingService;
            this.urlHelper = urlHelper;
            this.httpClient = new HttpClient();
        }

        #endregion

        #region Public Methods
        #if Release
                public async Task PingSearchEngines()
                {

                    foreach (string sitemapPingLocation in SitemapPingLocations)
                    {
                        string url = sitemapPingLocation + 
                            this.urlHelper.Encode(this.urlHelper.AbsoluteRouteUrl(HomeControllerRoute.GetSitemapXml));
                        HttpResponseMessage response = await this.httpClient.GetAsync(url);
                        if (!response.IsSuccessStatusCode)
                        {
                            HttpRequestException exception = new HttpRequestException(string.Format(
                                CultureInfo.InvariantCulture,
                                "Pinging search engine {0}. Response status code does not indicate success: {1} ({2}).",
                                url,
                                (int)response.StatusCode,
                                response.ReasonPhrase));
                            this.loggingService.Log(exception);
                        }
                    }
                }
        #else
        public Task PingSearchEngines()
        {
            return Task.FromResult<object>(null);
        }
        #endif

        #endregion
    }
}