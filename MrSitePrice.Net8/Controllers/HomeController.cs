using Microsoft.AspNetCore.Mvc;
using MrSitePrice.Net8.Models.ViewModels;
using MrSitePrice.Net8.Models;
using MrSitePrice.Net8.Data.Interfaces;
using MrSitePrice.Net8.Services.BrowserConfig;
using MrSitePrice.Net8.Services.Feed;
using MrSitePrice.Net8.Services.Manifest;
using MrSitePrice.Net8.Services.OpenSearch;
using MrSitePrice.Net8.Services.Robots;
using MrSitePrice.Net8.Services.Sitemap;
using MrSitePrice.Net8.Services.Analysis;
using MrSitePrice.Net8.Constants;

namespace MrSitePrice.Net8.Controllers
{
    public class HomeController : Controller
    {
        private readonly ISeoRepository _seoRepository;
        private readonly IBrowserConfigService _browserConfigService;
        private readonly IFeedService _feedService;
        private readonly IManifestService _manifestService;
        private readonly IOpenSearchService _openSearchService;
        private readonly IRobotsService _robotsService;
        private readonly ISitemapService _sitemapService;
        private readonly ISiteAnalysisOrchestrator _analysisOrchestrator;

        public HomeController(
            ISeoRepository seoRepository,
            IBrowserConfigService browserConfigService,
            IFeedService feedService,
            IManifestService manifestService,
            IOpenSearchService openSearchService,
            IRobotsService robotsService,
            ISitemapService sitemapService,
            ISiteAnalysisOrchestrator analysisOrchestrator)
        {
            _seoRepository = seoRepository;
            _browserConfigService = browserConfigService;
            _feedService = feedService;
            _manifestService = manifestService;
            _openSearchService = openSearchService;
            _robotsService = robotsService;
            _sitemapService = sitemapService;
            _analysisOrchestrator = analysisOrchestrator;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            if (HttpContext.Items.TryGetValue("Subdomain", out var subdomain) && subdomain != null)
            {
                return await WebsiteWorth(subdomain.ToString()!);
            }

            var modelMain = new HomePageViewModel();
            modelMain.TotalCalculatedDomain = await _seoRepository.GetTotalCalWebsite();
            modelMain.TopDomainByWorth = await _seoRepository.GetDimainDataByFilter(0, 45, 1, "", "", "", "");
            modelMain.TopDomainByAlexaRank = await _seoRepository.GetDimainDataByFilter(0, 45, 2, "", "", "", "");
            modelMain.RecentlyAnalyzeWebsite = await _seoRepository.GetDimainDataByFilter(0, 50, 3, "", "", "", "");
            modelMain.RecentlyViewedWebsite = await _seoRepository.GetDimainDataByFilter(0, 50, 3, "", "", "", "");
            return View(modelMain);
        }

        [HttpPost("")]
        public async Task<IActionResult> Index(HomePageViewModel model)
        {
            if (ModelState.IsValid && !string.IsNullOrEmpty(model.domainUrl))
            {
                var info = await _seoRepository.IsHostInfoExits(model.domainUrl);
                if (string.IsNullOrEmpty(info.DomainID))
                {
                    return RedirectToAction(nameof(AnalyzeSite), new { domainUrl = model.domainUrl });
                }
                return RedirectToAction(nameof(WebsiteWorth), new { domainUrl = model.domainUrl });
            }
            return View(model);
        }

        [HttpGet("calculate-site/{domainUrl}")]
        public IActionResult AnalyzeSite(string domainUrl)
        {
            var model = new HomePageViewModel { domainUrl = domainUrl, isValidModel = true };
            return View(model);
        }

        [HttpPost("analyze-task")]
        public async Task<IActionResult> AnalyzeSiteTask(string domainUrl, string connectionId)
        {
            var result = await _analysisOrchestrator.AnalyzeSiteAsync(domainUrl, connectionId);
            await _seoRepository.SEOMainDataInsert(result);
            return RedirectToAction(nameof(WebsiteWorth), new { domainUrl = domainUrl });
        }

        [HttpGet("website-worth/{domainUrl}")]
        public async Task<IActionResult> WebsiteWorth(string domainUrl)
        {
            var model = await _seoRepository.DomainCompleteInfoByName(domainUrl);
            if (model == null)
            {
                return RedirectToAction(nameof(AnalyzeSite), new { domainUrl = domainUrl });
            }
            return View("WebsiteWorth", model);
        }

        [HttpGet("about-us")]
        public IActionResult About()
        {
            return View();
        }

        [HttpGet("contact")]
        public IActionResult Contact()
        {
            return View(new Contact());
        }

        [HttpPost("contact")]
        public async Task<IActionResult> Contact(Contact model)
        {
            if (ModelState.IsValid)
            {
                model.IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _seoRepository.SaveContactInfo(model);
                return RedirectToAction(nameof(Contact));
            }
            return View(model);
        }

        [HttpGet("robots.txt")]
        public IActionResult RobotsText()
        {
            string content = _robotsService.GetRobotsText();
            return Content(content, "text/plain");
        }

        [HttpGet("manifest.json")]
        public IActionResult ManifestJson()
        {
            return Content(_manifestService.GetManifestJson(), "application/json");
        }

        [HttpGet("browserconfig.xml")]
        public IActionResult BrowserConfigXml()
        {
            return Content(_browserConfigService.GetBrowserConfigXml(), "text/xml");
        }

        [HttpGet("opensearch.xml")]
        public IActionResult OpenSearchXml()
        {
            return Content(_openSearchService.GetOpenSearchXml(), "text/xml");
        }
    }
}