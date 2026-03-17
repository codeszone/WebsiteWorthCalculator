using System;
using System.Net;
using System.Text;
using System.Web.Mvc;
using Newtonsoft.Json;
using System.Threading;
using mrsiteprice.Model;
using System.Diagnostics;
using Boilerplate.Web.Mvc;
using mrsiteprice.Services;
using mrsiteprice.Constants;
using System.Threading.Tasks;
using mrsiteprice.DataAccess;
using mrsiteprice.Model.Tools;
using GoDaddy.PublicSuffixData;
using mrsiteprice.Website.Hubs;
using mrsiteprice.Website.Model;
using System.Collections.Generic;
using Boilerplate.Web.Mvc.Filters;
using mrsiteprice.Model.ViewModel;
using mrsiteprice.UtillityLibrary;
using System.Net.NetworkInformation;
using mrsiteprice.Website.Attributes;
using mrsiteprice.Website.UtillityLibrary;
using mrsiteprice.Website.Model.ViewModel;

namespace mrsiteprice.Controllers
{
    [AuthAttribute]
    public class HomeController : Controller
    {
        #region Fields

        private readonly IBrowserConfigService browserConfigService;
        private readonly IFeedService feedService;
        private readonly IManifestService manifestService;
        private readonly IOpenSearchService openSearchService;
        private readonly IRobotsService robotsService;
        private readonly ISitemapService sitemapService;
        private readonly SeoMainService seoMainService = new SeoMainService();
        public string msg = "Process Started..."; public int count = 100;
        #endregion

        #region Constructors

        public HomeController(IBrowserConfigService browserConfigService, IFeedService feedService, IManifestService manifestService, IOpenSearchService openSearchService, IRobotsService robotsService, ISitemapService sitemapService)
        {
            this.browserConfigService = browserConfigService;
            this.feedService = feedService;
            this.manifestService = manifestService;
            this.openSearchService = openSearchService;
            this.robotsService = robotsService;
            this.sitemapService = sitemapService;
        }

        #endregion

        [Route("", Name = HomeControllerRoute.GetIndex)]
        public async Task<ActionResult> Index()
        {
            string subDomain = CommanUtilities.GetCurrentSubDomain();
            if (subDomain != "")
            {
                DomainInfo _DomainInfo = await seoMainService.CheckWebsiteIsExitWithOutDot(subDomain.Trim());
                if (_DomainInfo.DomainID == "")
                {
                    return RedirectToActionPermanent("AnalyzeSite", new { domainUrl = _DomainInfo.DomainURL });
                }
                else if (_DomainInfo.DomainID != "" && _DomainInfo.IsActive == false)
                {
                    TempData["WebsiteForManualCheck"] = _DomainInfo.DomainURL;
                    return RedirectToActionPermanent("PolicyWarning");
                }
                else
                {
                    string NonProtocolURL = CommanUtilities.RemoveProtocol(_DomainInfo.DomainURL);
                    var dataStore = new PublicSuffixDataStore();
                    var DomainTLD = dataStore.GetTldAsync(_DomainInfo.DomainURL);
                    var SeoInfo = seoMainService.GetCompleteSeoInfo(NonProtocolURL);
                    var RecentlyAnalyzeWebsite = seoMainService.GetDimainDataByFilter(0, 9, 3, "", "", "", "");
                    ViewBag.RecentlyAnalyzeWebsite = await RecentlyAnalyzeWebsite;
                    string Extension = await DomainTLD;
                    SeoMain model = await SeoInfo;
                    model.Extension = Extension;
                    model.ProtocolWWWURL = CommanUtilities.AddProtocol("www." + NonProtocolURL);
                    return View("WebsiteWorth", model);
                }
            }
            HomePageViewModel modelMain = new HomePageViewModel();
            var TopDomainByWorth = seoMainService.GetDimainDataByFilter(0, 45, 1, "", "", "", "");
            var TopDomainByAlexaRank = seoMainService.GetDimainDataByFilter(0, 45, 2, "", "", "", "");
            var RecentlyAnalyzeWebsiteMain = seoMainService.GetDimainDataByFilter(0, 50, 3, "", "", "", "");
            var RecentlyViewedWebsite = seoMainService.GetDimainDataByFilter(0, 50, 3, "", "", "", "");
            var TotalCalWebsite = seoMainService.GetTotalCalWebsite();
            modelMain.TotalCalculatedDomain = await TotalCalWebsite;
            modelMain.TopDomainByWorth = await TopDomainByWorth;
            modelMain.TopDomainByAlexaRank = await TopDomainByAlexaRank;
            modelMain.RecentlyAnalyzeWebsite = await RecentlyAnalyzeWebsiteMain;
            modelMain.RecentlyViewedWebsite = await RecentlyViewedWebsite;
            return this.View(modelMain);
        }

        [HttpPost]
        [Route("", Name = HomeControllerRoute.GetPostIndex)]
        public async Task<ActionResult> Index(HomePageViewModel model)
        {
            if (ModelState.IsValid)
            {
                string domainUrl = await CommanUtilities.GetFinalRedirectedUrl(CommanUtilities.RemoveProtocol(model.domainUrl.Replace(" ", "").Trim()));
                DomainInfo _DomainInfo = await seoMainService.CheckWebsiteIsExit(domainUrl);
                if (_DomainInfo.DomainID == "")
                {
                    return RedirectToActionPermanent("AnalyzeSite", new { domainUrl = domainUrl });
                }
                else if (_DomainInfo.DomainID != "" && _DomainInfo.IsActive == true)
                {
                    return RedirectToActionPermanent("WebsiteWorth", new { domainUrl = domainUrl });
                }
                else if (_DomainInfo.DomainID != "" && _DomainInfo.IsActive == false)
                {
                    TempData["WebsiteForManualCheck"] = domainUrl;
                    return RedirectToActionPermanent("PolicyWarning");
                }
            }
            return View(model);
        }

        [Route("GetCalculationWorthWidget", Name = HomeControllerRoute.GetCalculationWorthWidget)]
        public PartialViewResult CalculationWorthWidget()
        {
            HomePageViewModel model = new HomePageViewModel();
            return this.PartialView(model);
        }

        [HttpPost]
        [Route("GetCalculationWorthWidget", Name = HomeControllerRoute.GetPostCalculationWorthWidget)]
        public async Task<ActionResult> CalculationWorthWidget(HomePageViewModel model)
        {
            if (ModelState.IsValid)
            {
                string domainUrl = await CommanUtilities.GetFinalRedirectedUrl(CommanUtilities.RemoveProtocol(model.domainUrl));
                DomainInfo _DomainInfo = await seoMainService.CheckWebsiteIsExit(domainUrl);

                if (_DomainInfo.DomainID == "")
                {
                    return RedirectToActionPermanent("AnalyzeSite", new { domainUrl = domainUrl });
                }
                else if (_DomainInfo.DomainID != "" && _DomainInfo.IsActive == true)
                {
                    return RedirectToActionPermanent("WebsiteWorth", new { domainUrl = domainUrl });
                }
                else if (_DomainInfo.DomainID != "" && _DomainInfo.IsActive == false)
                {
                    TempData["WebsiteForManualCheck"] = domainUrl;
                    return RedirectToActionPermanent("PolicyWarning");
                }
            }
            return PartialView(model);
        }

        [HttpGet]
        [Route("calculate-site/{domainUrl}", Name = HomeControllerRoute.GetAnalyzeSite)]
        public async Task<ActionResult> AnalyzeSite(string domainUrl)
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            domainUrl = domainUrl.Replace(" ", "").Trim();
            HomePageViewModel model = new HomePageViewModel();
            model.domainUrl = domainUrl;
            var dataStore = new PublicSuffixDataStore();
            string DomainTLD = await dataStore.GetTldAsync(domainUrl);
            DomainTLD = DomainTLD.Trim();
            string domainWithOutTDL = "";
            if (DomainTLD != "")
            {
                DomainTLD = "." + DomainTLD;
                domainWithOutTDL = domainUrl.Replace(DomainTLD, "");
            }

            if (string.IsNullOrEmpty(domainWithOutTDL))
            {
                ModelState.AddModelError("domainUrl", "Please enter domain url");
            }
            if (!string.IsNullOrEmpty(domainUrl))
            {
                if (domainWithOutTDL.Contains("."))
                {
                    ModelState.AddModelError("domainUrl", "Please enter valid domian url");
                }
            }
            else
            {
                ModelState.AddModelError("domainUrl", "Please enter valid domian url");
            }
            if (ModelState.IsValid)
            {
                DomainInfo _DomainInfo = await seoMainService.CheckWebsiteIsExit(domainUrl);
                if (_DomainInfo.DomainID != "" && _DomainInfo.IsActive == true)
                {
                    if (_DomainInfo.DaysBefore <= 7)
                    {
                        return RedirectToActionPermanent("WebsiteWorth", new { domainUrl = domainUrl });
                    }
                }
                else if (_DomainInfo.DomainID != "" && _DomainInfo.IsActive == false)
                {
                    TempData["WebsiteForManualCheck"] = domainUrl;
                    return RedirectToActionPermanent("PolicyWarning");
                }
                seoMainService.DomainTracking(model.domainUrl, "", 1);
                model.isValidModel = true;
            }
            else
            {
                model.isValidModel = false;
            }
            return View(model);
        }

        [HttpPost]
        public async Task<ActionResult> AnalyzeSiteTask(string domainUrl, string connectionID)
        {
            SeoMain model = new SeoMain();
            string NonProtocolURL = CommanUtilities.RemoveProtocol(domainUrl);
            string ProtocolURL = CommanUtilities.AddProtocol(NonProtocolURL);
            string ProtocolWWWURL = CommanUtilities.AddProtocol("www." + NonProtocolURL);

            MultiTaskProcess _MultiTaskProcess = new MultiTaskProcess(System.Web.HttpContext.Current.Request.UserHostAddress.ToString(), System.Web.HttpContext.Current.Request.UserHostAddress.ToString());
            _MultiTaskProcess.WithProtocolUrl = ProtocolURL;
            _MultiTaskProcess.WithOutProtocolUrl = NonProtocolURL;

            //var PhantomJSAsyncTask = _MultiTaskProcess.PhantomJSAsync();
            //var CutyCaptAsyncTask = _MultiTaskProcess.CutyCaptAsync();
            //var IECaptAsyncTask = _MultiTaskProcess.IECaptAsync();
            //var ConvertHTMLtoImageAsyncTask = _MultiTaskProcess.ConvertHTMLtoImageAsync();

            if (await seoMainService.HostInfoExitsOrEligibleForUpdate(NonProtocolURL))
            {
                var SiteAdviceGoogleTask = _MultiTaskProcess.GetSiteAdviceGoogleAsync(); var SiteAdviceMyWotTask = _MultiTaskProcess.GetSiteAdviceMyWotAsync();
                var SiteAdviceMcafeeTask = _MultiTaskProcess.GetSiteAdviceMcafeeAsync(); var SiteAdviceAvgTask = _MultiTaskProcess.GetSiteAdviceAvgAsync();
                var SiteAdviceNortonTask = _MultiTaskProcess.GetSiteAdviceNortonAsync();

                bool IsWebsiteRestict = false; bool IsWebsiteForManualCheck = true; MetaTagsData ScrapHtml = null; String SiteAdviceGoogle = null;
                mcafeeclass SiteAdviceMcafee = null; String SiteAdviceAvg = null; String SiteAdviceNorton = null; String SiteAdviceMyWot = null;
                List<string> BadKewordList;

                seoMainService.DomainTracking(domainUrl, "", 1);
                ProgressHub.SendMessage("Checking this website is child friendly or not.", count, 10, connectionID);
                MetaTagFromHtml _MetaTagFromHtml = _MultiTaskProcess.CheckHtmlIsAccordingOpenDNS();

                var BadKeywordCheckTask = seoMainService.IsCheckBadKeywordHave(_MetaTagFromHtml.docHtml);
                ProgressHub.SendMessage("Checking this website is child friendly or not..", count, 11, connectionID);
                SiteAdviceMyWot = await SiteAdviceMyWotTask;
                ProgressHub.SendMessage("Checking this website is child friendly or not...", count, 12, connectionID);
                SiteAdviceGoogle = await SiteAdviceGoogleTask;
                ProgressHub.SendMessage("Checking this website is child friendly or not", count, 13, connectionID);
                SiteAdviceMcafee = await SiteAdviceMcafeeTask;
                ProgressHub.SendMessage("Checking this website is child friendly or not.", count, 14, connectionID);
                SiteAdviceAvg = await SiteAdviceAvgTask;
                ProgressHub.SendMessage("Checking this website is child friendly or not..", count, 15, connectionID);
                SiteAdviceNorton = await SiteAdviceNortonTask;
                ProgressHub.SendMessage("Checking this website is child friendly or not...", count, 16, connectionID);
                BadKewordList = await BadKeywordCheckTask;
                ProgressHub.SendMessage("Checking this website is child friendly or not.", count, 17, connectionID);
                IsWebsiteRestict = _MetaTagFromHtml.MetaTagsDataHtml.IsResticted;
                if (!_MetaTagFromHtml.MetaTagsDataHtml.IsResticted)
                {
                    if (SiteAdviceMyWot == "")
                    {
                        SiteAdviceMyWot = await SiteAdviceMyWotTask;
                    }
                    if (SiteAdviceMyWot == "may be porn" || SiteAdviceMyWot == "pure porn" || SiteAdviceMyWot == "warning")
                    {
                        IsWebsiteRestict = true;
                        if (SiteAdviceMcafee == null)
                        {
                            SiteAdviceMcafee = await _MultiTaskProcess.GetSiteAdviceMcafeeAsync();
                        }
                        if (SiteAdviceMcafee != null)
                        {
                            if (SiteAdviceMcafee.category.Trim() == "")
                            {
                                _MetaTagFromHtml.MetaTagsDataHtml.RestictionText = "Due to our policy we are not able to process you request. this website have not good rating in mywot";
                            }
                            else
                            {
                                _MetaTagFromHtml.MetaTagsDataHtml.RestictionText = "This site was categorized in: " + SiteAdviceMcafee.category.Trim() + ". Due to our policy we are not able to process you request.";
                            }
                        }
                        else
                        {
                            _MetaTagFromHtml.MetaTagsDataHtml.RestictionText = "Due to our policy we are not able to process you request. this website have not good rating in mywot";
                        }
                    }
                    else
                    {
                        if (SiteAdviceMcafee == null)
                        {
                            SiteAdviceMcafee = await _MultiTaskProcess.GetSiteAdviceMcafeeAsync();
                        }
                        if (SiteAdviceMcafee != null)
                        {
                            if (SiteAdviceMcafee.category.Trim() != "")
                            {
                                //Here we can check on mcafee restricted category 
                                if (SiteAdviceMcafee.category.Trim().ToLower().Contains("porn"))
                                {
                                    IsWebsiteRestict = true;
                                    _MetaTagFromHtml.MetaTagsDataHtml.RestictionText = SiteAdviceMcafee.category.Trim() + ". Due to our policy we are not able to process you request.";
                                }
                                else
                                {
                                    if (BadKewordList.Count > 0)
                                    {
                                        IsWebsiteRestict = true;
                                        _MetaTagFromHtml.MetaTagsDataHtml.RestictionText = string.Join(",", BadKewordList);
                                    }
                                    else
                                    {
                                        if (SiteAdviceMcafee.category.Trim() != "untested")
                                        {
                                            IsWebsiteForManualCheck = false;
                                        }
                                        else
                                        {
                                            IsWebsiteForManualCheck = true;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (SiteAdviceMcafee.state == "caution")
                                {
                                    IsWebsiteRestict = true;
                                    _MetaTagFromHtml.MetaTagsDataHtml.RestictionText = "According mcafee siteadvisor this website can be illegal content etc.";
                                }
                                if (BadKewordList.Count > 0)
                                {
                                    IsWebsiteRestict = true;
                                    _MetaTagFromHtml.MetaTagsDataHtml.RestictionText = string.Join(",", BadKewordList);
                                }
                                else
                                {
                                    IsWebsiteForManualCheck = true;
                                }
                            }
                        }
                        else
                        {
                            if (BadKewordList.Count > 0)
                            {
                                IsWebsiteRestict = true;
                                _MetaTagFromHtml.MetaTagsDataHtml.RestictionText = string.Join(",", BadKewordList);
                            }
                            else
                            {
                                IsWebsiteForManualCheck = true;
                            }
                        }
                    }
                    if (!IsWebsiteRestict)
                    {
                        if (!string.IsNullOrEmpty(_MetaTagFromHtml.MetaTagsDataHtml.MetaTagsData.GoogleAdsenseId))
                        {
                            IsWebsiteForManualCheck = false;
                        }
                    }
                }
                ProgressHub.SendMessage("Checking this website is child friendly or not..", count, 18, connectionID);
                if (!IsWebsiteRestict)
                {
                    model.IsActive = IsWebsiteForManualCheck ? false : true;

                    Alexa Alexa = null; List<string> HeadersAnalysis = null; LocationData WebsiteHostLocation = null;
                    GooglePageSpeed GooglePageSpeed = null; String BingIndexPage = null; String GoogleIndexPage = null; Int64 GoogleBackLinks = 0;
                    SocialSignal SocialSignal = null; mrsiteprice.UtillityLibrary.WhoisData WhoisStats = null;
                    String IPAddress = null;

                    //var PortScanTask = _MultiTaskProcess.GetPortScanAsync();
                    var TraceRouteTask = _MultiTaskProcess.GetTraceRouteAsync();
                    var PingInfoTask = _MultiTaskProcess.GetPingInfoAsync();

                    var WhoisStatsTask = _MultiTaskProcess.GetWhoisStatsAsync();
                    var GooglePageSpeedTask = _MultiTaskProcess.GetGooglePageSpeedAsync();
                    var HeadersAnalysisTask = _MultiTaskProcess.GetHeadersAnalysisAsync();
                    var AlexaTask = _MultiTaskProcess.GetAlexaAsync();
                    var WebsiteHostLocationTask = _MultiTaskProcess.GetWebsiteHostLocationAsync();
                    var BingIndexPageTask = _MultiTaskProcess.GetBingIndexPageAsync();
                    var GoogleIndexPageTask = _MultiTaskProcess.GetGoogleIndexPageAsync();
                    var GoogleBackLinksTask = _MultiTaskProcess.GetGoogleBackLinksAsync();
                    var SocialSignalTask = _MultiTaskProcess.GetSocialSignalAsync();
                    var IPAddressTask = _MultiTaskProcess.GetIPFromHostNameAsync();
                    for (int x = 18; x <= count; x++)
                    {
                        Thread.Sleep(100);
                        if (x == 19)
                        {
                            msg = "this website is child friendly. Futher process is starting ";
                            Alexa = await AlexaTask;
                        }
                        if (x == 21)
                        {
                            msg = "Process Gathering Alexa Data";
                            Alexa = await AlexaTask;
                        }
                        else if (x == 25)
                        {
                            msg = "Process Gathering Meta Information";
                            ScrapHtml = _MetaTagFromHtml.MetaTagsDataHtml.MetaTagsData;
                        }
                        else if (x == 30)
                        {
                            msg = "Process Gathering Header Information";
                            HeadersAnalysis = await HeadersAnalysisTask;
                        }
                        else if (x == 40)
                        {
                            msg = "Process Gathering Google PageSpeed Data";
                            GooglePageSpeed = await GooglePageSpeedTask;
                        }
                        else if (x == 45)
                        {
                            msg = "Process Gathering Host Information";
                            WebsiteHostLocation = await _MultiTaskProcess.GetWebsiteHostLocationAsync();
                        }
                        else if (x == 50)
                        {
                            msg = "Process Gathering Search Engines Data";
                            BingIndexPage = await BingIndexPageTask;
                            GoogleIndexPage = await GoogleIndexPageTask;
                            GoogleBackLinks = await GoogleBackLinksTask;
                        }
                        else if (x == 60)
                        {
                            msg = "Process Gathering Social Data";
                            SocialSignal = await SocialSignalTask;
                        }
                        else if (x == 70)
                        {
                            msg = "Process Gathering WHOIS Information";
                            WhoisStats = await WhoisStatsTask;
                            Ping pingSender = new Ping();
                            var pingSucess = IPStatus.Unknown; PingReply reply = null;
                            try { reply = pingSender.Send("www." + NonProtocolURL); pingSucess = reply.Status; }
                            catch { }
                            if (pingSucess == IPStatus.Success)
                            {
                                if (!string.IsNullOrEmpty(reply.Address.ToString())) { IPAddress = reply.Address.ToString(); } else { IPAddress = await IPAddressTask; }
                            }
                            else
                            {
                                IPAddress = await IPAddressTask;
                            }
                        }
                        else if (x == 80)
                        {
                            msg = "Generate Website Thumbnail Process";
                            model.IsNoImage = await _MultiTaskProcess.FinallyCreateImageAsync();
                            msg = "Generate Website Thumbnail End";
                        }
                        else if (x == 90)
                        {
                            msg = "Save data in database";
                            model.PingInfo = null;
                            try { model.HeadersAnalysis = HeadersAnalysis; }
                            catch { model.HeadersAnalysis = null; }
                            try { model.HostName = _MultiTaskProcess.WithOutProtocolUrl; }
                            catch { model.HostName = ""; }
                            try { model.IPAddress = IPAddress; }
                            catch { model.IPAddress = ""; }
                            try { model.MetaTags = ScrapHtml; }
                            catch { model.MetaTags = null; }
                            try { model.WebsiteHostLocation = WebsiteHostLocation; }
                            catch { model.WebsiteHostLocation = null; }
                            try { model.whois = WhoisStats; }
                            catch { model.whois = null; }
                            try { model.alexa = Alexa; }
                            catch { model.alexa = null; }
                            try { model.GooglePageRank = 0; }
                            catch { model.GooglePageRank = 0; }
                            try { model.GooglePageSpeed = GooglePageSpeed; }
                            catch { model.GooglePageSpeed = null; }
                            try { model.GoogleIndex = GoogleIndexPage; }
                            catch { model.GoogleIndex = "0"; }
                            try { model.SiteAdviceMyWot = SiteAdviceMyWot; }
                            catch { model.SiteAdviceMyWot = ""; }
                            try { model.SiteAdviceGoogle = SiteAdviceGoogle; }
                            catch { model.SiteAdviceGoogle = ""; }
                            try { model.SiteAdviceMcafee = SiteAdviceMcafee.state; }
                            catch { model.SiteAdviceMcafee = ""; }
                            try { model.SiteAdviceMcafeeCategory = SiteAdviceMcafee.category; }
                            catch { model.SiteAdviceMcafeeCategory = ""; }
                            try { model.SiteAdviceAvg = SiteAdviceAvg; }
                            catch { model.SiteAdviceAvg = ""; }
                            try { model.SiteAdviceNorton = SiteAdviceNorton; }
                            catch { model.SiteAdviceNorton = ""; }
                            try { model.BingIndex = BingIndexPage; }
                            catch { model.BingIndex = "0"; }
                            try { model.buffer = SocialSignal.shares.buffer; }
                            catch { model.buffer = 0; }
                            try { model.facebook = SocialSignal.shares.facebook; }
                            catch { model.facebook = 0; }
                            try { model.google = SocialSignal.shares.google; }
                            catch { model.google = 0; }
                            try { model.hackernews = SocialSignal.shares.hackernews; }
                            catch { model.hackernews = 0; }
                            try { model.hatena = SocialSignal.shares.hatena; }
                            catch { model.hatena = 0; }
                            try { model.linkedin = SocialSignal.shares.linkedin; }
                            catch { model.linkedin = 0; }
                            try { model.mailru = SocialSignal.shares.mailru; }
                            catch { model.mailru = 0; }
                            try { model.odnoklassniki = SocialSignal.shares.odnoklassniki; }
                            catch { model.odnoklassniki = 0; }
                            try { model.pinterest = SocialSignal.shares.pinterest; }
                            catch { model.pinterest = 0; }
                            try { model.pocket = SocialSignal.shares.pocket; }
                            catch { model.pocket = 0; }
                            try { model.reddit = SocialSignal.shares.reddit; }
                            catch { model.reddit = 0; }
                            try { model.scoopit = SocialSignal.shares.scoopit; }
                            catch { model.scoopit = 0; }
                            try { model.stumbleupon = SocialSignal.shares.stumbleupon; }
                            catch { model.stumbleupon = 0; }
                            try { model.twitter = SocialSignal.shares.twitter; }
                            catch { model.twitter = 0; }
                            try { model.vk = SocialSignal.shares.vk; }
                            catch { model.vk = 0; }
                            try { model.weibo = SocialSignal.shares.weibo; }
                            catch { model.weibo = 0; }
                            try { model.xing = SocialSignal.shares.xing; }
                            catch { model.xing = 0; }
                            try { model.GoogleBackLinks = GoogleBackLinks; }
                            catch { model.GoogleBackLinks = 0; }
                            double WebsitePrRate = 0.0; double WebsitePrice = 0.0; Int64 alexaRank = 0; Int64 GoogleIndex = 0;
                            if (model.alexa == null) { alexaRank = 0; } else { try { alexaRank = Convert.ToInt64(model.alexa.TrafficRank); } catch { alexaRank = 0; } }
                            if (string.IsNullOrEmpty(model.GoogleIndex.Trim())) { GoogleIndex = 0; } else { try { GoogleIndex = Convert.ToInt64(model.GoogleIndex); } catch { GoogleIndex = 0; } }
                            _MultiTaskProcess.CalculateWebsiteCost(model.facebook, model.google, model.twitter, GoogleIndex, Convert.ToInt64(model.BingIndex), Convert.ToInt64(model.BingIndex), Convert.ToInt64(model.GooglePageRank), Convert.ToInt64(model.GoogleBackLinks), alexaRank, out WebsitePrRate, out WebsitePrice);
                            try { model.EstimatorUniqueData = _MultiTaskProcess.estimatorUniqueData(Convert.ToInt32(model.alexa.TrafficRank)); }
                            catch { model.EstimatorUniqueData = null; }
                            try { model.WebsitePrRate = WebsitePrRate; }
                            catch { model.WebsitePrRate = 0; }
                            try { model.WebsitePrice = WebsitePrice + model.EstimatorUniqueData.EstimatedYearlyAdsRevenue; }
                            catch { model.WebsitePrice = 0; }
                            try { model.WebsitePriceShort = _MultiTaskProcess.getShortPrice(WebsitePrice + model.EstimatorUniqueData.EstimatedYearlyAdsRevenue); }
                            catch { model.WebsitePriceShort = ""; }
                            try { model.WorthPriceImage = _MultiTaskProcess.GetWorthImageSync(model.WebsitePriceShort); }
                            catch { model.WorthPriceImage = ""; }
                            try { model.WebsiteImage = _MultiTaskProcess.FinalImagePathForSave(); }
                            catch { model.WebsiteImage = ""; }

                            try { model.PingInfo = await PingInfoTask; }
                            catch { model.PingInfo = null; }
                            try { model.TraceRoute = await TraceRouteTask; }
                            catch { model.TraceRoute = null; }
                            //try { model.PortScan = await PortScanTask; }
                            //catch { model.PortScan = null; }


                            seoMainService.SEOMainDataInsert(model);
                        }
                        else if (x == 100)
                        {
                            seoMainService.DomainTracking(domainUrl, "", 2);
                            msg = "Process Completed!...";
                        }
                        ProgressHub.SendMessage(msg, count, x, connectionID);
                    }
                }
                else
                {
                    seoMainService.DomainTracking(domainUrl, _MetaTagFromHtml.MetaTagsDataHtml.RestictionText, 3);
                    ProgressHub.SendMessage(_MetaTagFromHtml.MetaTagsDataHtml.RestictionText, count, 100, connectionID);
                    Thread.Sleep(50);
                    TempData["RestictionText"] = _MetaTagFromHtml.MetaTagsDataHtml.RestictionText;
                    return RedirectToActionPermanent("PolicyWarning");
                }
            }
            //await _MultiTaskProcess.FinallyCreateImageAsync();
            ProgressHub.SendMessage("Please wait report is generated...", connectionID);
            Thread.Sleep(20);
            return RedirectToActionPermanent("WebsiteWorth", new { domainUrl = domainUrl });
        }

        [Route("policy-warning", Name = HomeControllerRoute.GetPolicyWarning)]
        public async Task<ActionResult> PolicyWarning()
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            if (TempData["RestictionText"] != null)
            {
                ViewBag.RestictionText = Convert.ToString(TempData["RestictionText"]).Trim();
            }
            else
            {
                ViewBag.RestictionText = "";
            }
            if (TempData["WebsiteForManualCheck"] != null)
            {
                ViewBag.WebsiteForManualCheck = Convert.ToString(TempData["WebsiteForManualCheck"]).Trim();
            }
            else
            {
                ViewBag.WebsiteForManualCheck = "";
            }
            return View(HomeControllerAction.PolicyWarning);
        }

        [Route("website-value/{domainUrl?}", Name = HomeControllerRoute.GetWebsiteWorth)]
        public async Task<ActionResult> WebsiteWorth(string domainUrl)
        {
            if (domainUrl != "")
            {
                return RedirectPermanent("http://" + domainUrl.Replace(".", "") + ".mrsiteprice.com");
            }
            else
            {
                string NonProtocolURL = CommanUtilities.RemoveProtocol(domainUrl);
                DomainInfo _DomainInfo = await seoMainService.CheckWebsiteIsExit(domainUrl);
                var dataStore = new PublicSuffixDataStore();
                if (_DomainInfo.DomainID == "")
                {
                    return RedirectToActionPermanent("AnalyzeSite", new { domainUrl = domainUrl });
                }
                else if (_DomainInfo.DomainID != "" && _DomainInfo.IsActive == false)
                {
                    TempData["WebsiteForManualCheck"] = domainUrl;
                    return RedirectToActionPermanent("PolicyWarning");
                }
                else
                {
                    var DomainTLD = dataStore.GetTldAsync(domainUrl);
                    var SeoInfo = seoMainService.GetCompleteSeoInfo(NonProtocolURL);
                    var RecentlyAnalyzeWebsite = seoMainService.GetDimainDataByFilter(0, 9, 3, "", "", "", "");
                    ViewBag.RecentlyAnalyzeWebsite = await RecentlyAnalyzeWebsite;
                    string Extension = await DomainTLD;
                    SeoMain model = await SeoInfo;
                    model.Extension = Extension;
                    model.ProtocolWWWURL = CommanUtilities.AddProtocol("www." + NonProtocolURL);
                    return this.View(model);
                }
            }
        }

        [Route("advertise-with-us", Name = HomeControllerRoute.GetAdvertise)]
        public ActionResult Advertise()
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            return this.View(HomeControllerAction.Advertise);
        }

        [Route("like-me", Name = HomeControllerRoute.GetLikeUs)]
        public ActionResult LikeUs()
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            return this.View(HomeControllerAction.LikeUs);
        }

        [Route("link-me", Name = HomeControllerRoute.GetLinkUs)]
        public async Task<ActionResult> LinkUs()
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            var RecentlyAnalyzeWebsite = seoMainService.GetDimainDataByFilter(0, 9, 3, "", "", "", "");
            ViewBag.RecentlyAnalyzeWebsite = await RecentlyAnalyzeWebsite;
            return this.View(HomeControllerAction.LinkUs);
        }

        [Route("frequently-asked-questions", Name = HomeControllerRoute.GetFAQ)]
        public ActionResult FAQ()
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            return this.View(HomeControllerAction.FAQ);
        }

        [Route("domain-by-extension/{extension}/{pageindex?}", Name = HomeControllerRoute.GetDomainByExtension)]
        public async Task<ActionResult> DomainByExtension(string extension, int pageindex = 0)
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            var records = new PagedList<SeoWebsitesData>();
            records.PageIndex = pageindex;
            records.PageSize = 15;
            records.Content = await seoMainService.GetDomainByExtension(extension, records.PageIndex, records.PageSize, 8, "", "", "", "");
            SeoWebsitesDataPagingViewModel model = new SeoWebsitesDataPagingViewModel();
            model.PagedListObj = records;
            model.Pager = Pager.Items(records.TotalRows).PerPage(records.PageSize).Move(records.PageIndex).Segment(10).Center();
            model.ParamValue = extension;
            return this.View(model);
        }

        [Route("website-top-worth/{pageindex?}", Name = HomeControllerRoute.GetWorthWiseWebsite)]
        public async Task<ActionResult> WorthWiseWebsite(int pageindex = 0)
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            var records = new PagedList<SeoWebsitesData>();
            records.PageIndex = pageindex;
            records.PageSize = 15;
            records.Content = await seoMainService.GetDimainDataByFilter(records.PageIndex, records.PageSize, 1, "", "", "", "");
            SeoWebsitesDataPagingViewModel model = new SeoWebsitesDataPagingViewModel();
            model.PagedListObj = records;
            model.Pager = Pager.Items(records.TotalRows).PerPage(records.PageSize).Move(records.PageIndex).Segment(10).Center();
            return this.View(model);
        }

        [Route("website-top-alexa-ranked/{pageindex?}", Name = HomeControllerRoute.GetMostVisitedWebsite)]
        public async Task<ActionResult> MostVisitedWebsite(int pageindex = 0)
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            var records = new PagedList<SeoWebsitesData>();
            records.PageIndex = pageindex;
            records.PageSize = 15;
            records.Content = await seoMainService.GetDimainDataByFilter(records.PageIndex, records.PageSize, 2, "", "", "", "");
            SeoWebsitesDataPagingViewModel model = new SeoWebsitesDataPagingViewModel();
            model.PagedListObj = records;
            model.Pager = Pager.Items(records.TotalRows).PerPage(records.PageSize).Move(records.PageIndex).Segment(10).Center();
            return this.View(model);
        }

        [Route("website-recently-analyze/{pageindex?}", Name = HomeControllerRoute.GetRecentlyAnalyzeWebsite)]
        public async Task<ActionResult> RecentlyAnalyzeWebsite(int pageindex = 0)
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            var records = new PagedList<SeoWebsitesData>();
            records.PageIndex = pageindex;
            records.PageSize = 15;
            records.Content = await seoMainService.GetDimainDataByFilter(records.PageIndex, records.PageSize, 3, "", "", "", "");
            SeoWebsitesDataPagingViewModel model = new SeoWebsitesDataPagingViewModel();
            model.PagedListObj = records;
            model.Pager = Pager.Items(records.TotalRows).PerPage(records.PageSize).Move(records.PageIndex).Segment(10).Center();
            return this.View(model);
        }

        [Route("website-hosted-ip/{ip?}/{pageindex?}", Name = HomeControllerRoute.GetHostedIP)]
        public async Task<ActionResult> HostedIP(string ip = "", int pageindex = 0)
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            var records = new PagedList<SeoWebsitesData>();
            records.PageIndex = pageindex;
            records.PageSize = 15;
            records.Content = await seoMainService.GetDimainDataByFilter(records.PageIndex, records.PageSize, 4, ip, "", "", "");
            SeoWebsitesDataPagingViewModel model = new SeoWebsitesDataPagingViewModel();
            model.PagedListObj = records;
            model.ParamValue = ip;
            model.Pager = Pager.Items(records.TotalRows).PerPage(records.PageSize).Move(records.PageIndex).Segment(10).Center();
            return this.View(model);
        }

        [Route("website-hosted-country/{country?}/{pageindex?}", Name = HomeControllerRoute.GetHostedCountry)]
        public async Task<ActionResult> HostedCountry(string country, int pageindex = 0)
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            var records = new PagedList<SeoWebsitesData>();
            records.PageIndex = pageindex;
            records.PageSize = 15;
            records.Content = await seoMainService.GetDimainDataByFilter(records.PageIndex, records.PageSize, 5, "", country.Replace("-", " "), "", "");
            SeoWebsitesDataPagingViewModel model = new SeoWebsitesDataPagingViewModel();
            model.PagedListObj = records;
            model.ParamValue = country;
            model.Pager = Pager.Items(records.TotalRows).PerPage(records.PageSize).Move(records.PageIndex).Segment(10).Center();
            return this.View(model);
        }

        [Route("website-hosted-region/{region?}/{pageindex?}", Name = HomeControllerRoute.GetHostedRegion)]
        public async Task<ActionResult> HostedRegion(string region, int pageindex = 0)
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            var records = new PagedList<SeoWebsitesData>();
            records.PageIndex = pageindex;
            records.PageSize = 15;
            records.Content = await seoMainService.GetDimainDataByFilter(records.PageIndex, records.PageSize, 6, "", "", region.Replace("-", " "), "");
            SeoWebsitesDataPagingViewModel model = new SeoWebsitesDataPagingViewModel();
            model.PagedListObj = records;
            model.ParamValue = region;
            model.Pager = Pager.Items(records.TotalRows).PerPage(records.PageSize).Move(records.PageIndex).Segment(10).Center();
            return this.View(model);
        }

        [Route("website-hosted-city/{city?}/{pageindex?}", Name = HomeControllerRoute.GetHostedCity)]
        public async Task<ActionResult> HostedCity(string city, int pageindex = 0)
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            var records = new PagedList<SeoWebsitesData>();
            records.PageIndex = pageindex;
            records.PageSize = 15;
            records.Content = await seoMainService.GetDimainDataByFilter(records.PageIndex, records.PageSize, 7, "", "", "", city.Replace("-", " "));
            SeoWebsitesDataPagingViewModel model = new SeoWebsitesDataPagingViewModel();
            model.PagedListObj = records;
            model.ParamValue = city;
            model.Pager = Pager.Items(records.TotalRows).PerPage(records.PageSize).Move(records.PageIndex).Segment(10).Center();
            return this.View(model);
        }

        [Route("about-us", Name = HomeControllerRoute.GetAbout)]
        public ActionResult About()
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            return this.View(HomeControllerAction.About);
        }

        [Route("privacy-policy", Name = HomeControllerRoute.GetPrivacyPolicy)]
        public ActionResult PrivacyPolicy()
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            return this.View(HomeControllerAction.PrivacyPolicy);
        }

        [Route("disclaimer", Name = HomeControllerRoute.GetDisclaimer)]
        public ActionResult Disclaimer()
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            return this.View(HomeControllerAction.Disclaimer);
        }

        [Route("newsletter", Name = HomeControllerRoute.GetNewsletter)]
        public PartialViewResult Newsletter()
        {
            Newsletter model = new Newsletter();
            return PartialView(model);
        }

        [HttpPost]
        [Route("newsletter", Name = HomeControllerRoute.GetPostNewsletter)]
        public PartialViewResult Newsletter(Newsletter model)
        {
            if (ModelState.IsValid)
            {
                Newsletter modelNew = new Newsletter();
                modelNew.newsletter_email = "";
                try
                {
                    modelNew.SucessfullMessg = "Thanks for subscribe..";
                    return PartialView(modelNew);
                }
                catch
                {
                    return PartialView(modelNew);
                }
            }
            return PartialView(model);
        }

        [Route("contact", Name = HomeControllerRoute.GetContact)]
        public ActionResult Contact()
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            Contact model = new Contact();
            if (TempData["SucessfullMessg"] != null)
            {
                model.SucessfullMessg = TempData["SucessfullMessg"].ToString();
            }
            if (TempData["ErrorMessg"] != null)
            {
                model.ErrorMessg = TempData["ErrorMessg"].ToString();
            }
            return this.View(model);
        }

        [HttpPost]
        [Route("contact", Name = HomeControllerRoute.GetPostContact)]
        public ActionResult Contact(Contact model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    model.IPAddress = System.Web.HttpContext.Current.Request.UserHostAddress.ToString();
                    seoMainService.SaveContactInfo(model);
                    TempData["SucessfullMessg"] = "Your query successfully submitted";
                    return RedirectToAction("Contact", "Home");
                }
                catch
                {
                    TempData["ErrorMessg"] = "Something was going wrong. Pls contact to administrator.";
                    return RedirectToAction("Contact", "Home");
                }
            }
            return View(model);
        }

        [OutputCache(CacheProfile = CacheProfileName.Feed)]
        [Route("feed", Name = HomeControllerRoute.GetFeed)]
        public async Task<ActionResult> Feed()
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            CancellationToken cancellationToken = this.Response.ClientDisconnectedToken;
            return new AtomActionResult(await this.feedService.GetFeed(cancellationToken));
        }

        [Route("search", Name = HomeControllerRoute.GetSearch)]
        public async Task<ActionResult> Search(string query)
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            return this.Redirect(string.Format("https://www.google.co.uk/?q=site:{0} {1}", this.Url.AbsoluteRouteUrl(HomeControllerRoute.GetIndex), query));
        }

        [NoTrailingSlash]
        [OutputCache(CacheProfile = CacheProfileName.BrowserConfigXml)]
        [Route("browserconfig.xml", Name = HomeControllerRoute.GetBrowserConfigXml)]
        public ActionResult BrowserConfigXml()
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            Trace.WriteLine(string.Format("browserconfig.xml requested. User Agent:<{0}>.", this.Request.Headers.Get("User-Agent")));
            string content = this.browserConfigService.GetBrowserConfigXml();
            return this.Content(content, ContentType.Xml, Encoding.UTF8);
        }

        [NoTrailingSlash]
        //[OutputCache(CacheProfile = CacheProfileName.ManifestJson)]
        [Route("manifest.json", Name = HomeControllerRoute.GetManifestJson)]
        public ActionResult ManifestJson()
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            Trace.WriteLine(string.Format("manifest.jsonrequested. User Agent:<{0}>.", this.Request.Headers.Get("User-Agent")));
            string content = this.manifestService.GetManifestJson();
            return this.Content(content, ContentType.Json, Encoding.UTF8);
        }

        [NoTrailingSlash]
        [OutputCache(CacheProfile = CacheProfileName.OpenSearchXml)]
        [Route("opensearch.xml", Name = HomeControllerRoute.GetOpenSearchXml)]
        public ContentResult OpenSearchXml()
        {
            Trace.WriteLine(string.Format("opensearch.xml requested. User Agent:<{0}>.", this.Request.Headers.Get("User-Agent")));
            string content = this.openSearchService.GetOpenSearchXml();
            return this.Content(content, ContentType.Xml, Encoding.UTF8);
        }

        [NoTrailingSlash]
        [OutputCache(CacheProfile = CacheProfileName.RobotsText)]
        [Route("robots.txt", Name = HomeControllerRoute.GetRobotsText)]
        public ActionResult RobotsText()
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            Trace.WriteLine(string.Format("robots.txt requested. User Agent:<{0}>.", this.Request.Headers.Get("User-Agent")));
            string content = this.robotsService.GetRobotsText();
            return this.Content(content, ContentType.Text, Encoding.UTF8);
        }

        //[NoTrailingSlash]
        //[Route("sitemap.xml", Name = HomeControllerRoute.GetSitemapXml)]
        //public ActionResult SitemapXml(int? index = null)
        //{
        //    string content = this.sitemapService.GetSitemapXml(index);
        //    if (content == null)
        //    {
        //        return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "Sitemap index is out of range.");
        //    }
        //    return this.Content(content, ContentType.Xml, Encoding.UTF8);
        //}

        [Route("adult-website-checker", Name = HomeControllerRoute.GetAdultWebsiteChecker)]
        public async Task<ActionResult> AdultWebsiteChecker()
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            AdultWebsite model = new AdultWebsite();
            return View(model);
        }

        [HttpPost]
        [Route("adult-website-checker", Name = HomeControllerRoute.PostAdultWebsiteChecker)]
        public async Task<ActionResult> AdultWebsiteChecker(AdultWebsite model)
        {
            //string NonProtocolURL = CommanUtilities.RemoveProtocol(model.domainUrl);
            //string ProtocolURL = CommanUtilities.AddProtocol(NonProtocolURL);
            //string ProtocolWWWURL = CommanUtilities.AddProtocol("www." + NonProtocolURL);
            //MultiTaskProcess _MultiTaskProcess = new MultiTaskProcess(System.Web.HttpContext.Current.Request.UserHostAddress.ToString(), System.Web.HttpContext.Current.Request.UserHostAddress.ToString());
            //_MultiTaskProcess.WithProtocolUrl = ProtocolURL;
            //_MultiTaskProcess.WithOutProtocolUrl = NonProtocolURL;

            //var SiteAdviceGoogleTask = _MultiTaskProcess.GetSiteAdviceGoogleAsync(); var SiteAdviceMyWotTask = _MultiTaskProcess.GetSiteAdviceMyWotAsync();
            //var SiteAdviceMcafeeTask = _MultiTaskProcess.GetSiteAdviceMcafeeAsync(); var SiteAdviceAvgTask = _MultiTaskProcess.GetSiteAdviceAvgAsync();
            //var SiteAdviceNortonTask = _MultiTaskProcess.GetSiteAdviceNortonAsync();

            //bool IsWebsiteRestict = false; bool IsWebsiteForManualCheck = true; MetaTagsData ScrapHtml = null; String SiteAdviceGoogle = null;
            //mcafeeclass SiteAdviceMcafee = null; String SiteAdviceAvg = null; String SiteAdviceNorton = null; String SiteAdviceMyWot = null;
            //List<string> BadKewordList;

            //MetaTagFromHtml _MetaTagFromHtml = _MultiTaskProcess.CheckHtmlIsAccordingOpenDNS();

            //var BadKeywordCheckTask = seoMainService.IsCheckBadKeywordHave(_MetaTagFromHtml.docHtml);
            //SiteAdviceMyWot = await SiteAdviceMyWotTask;
            //SiteAdviceGoogle = await SiteAdviceGoogleTask;
            //SiteAdviceMcafee = await SiteAdviceMcafeeTask;
            //SiteAdviceAvg = await SiteAdviceAvgTask;
            //SiteAdviceNorton = await SiteAdviceNortonTask;
            //BadKewordList = await BadKeywordCheckTask;
            //IsWebsiteRestict = _MetaTagFromHtml.MetaTagsDataHtml.IsResticted;
            //if (!_MetaTagFromHtml.MetaTagsDataHtml.IsResticted)
            //{
            //    if (SiteAdviceMyWot == "")
            //    {
            //        SiteAdviceMyWot = await SiteAdviceMyWotTask;
            //    }
            //    if (SiteAdviceMyWot == "may be porn" || SiteAdviceMyWot == "pure porn" || SiteAdviceMyWot == "warning")
            //    {
            //        IsWebsiteRestict = true;
            //        if (SiteAdviceMcafee == null)
            //        {
            //            SiteAdviceMcafee = await _MultiTaskProcess.GetSiteAdviceMcafeeAsync();
            //        }
            //        if (SiteAdviceMcafee != null)
            //        {
            //            if (SiteAdviceMcafee.category.Trim() == "")
            //            {
            //                _MetaTagFromHtml.MetaTagsDataHtml.RestictionText = "Due to our policy we are not able to process you request. this website have not good rating in mywot";
            //            }
            //            else
            //            {
            //                _MetaTagFromHtml.MetaTagsDataHtml.RestictionText = "This site was categorized in: " + SiteAdviceMcafee.category.Trim() + ". Due to our policy we are not able to process you request.";
            //            }
            //        }
            //        else
            //        {
            //            _MetaTagFromHtml.MetaTagsDataHtml.RestictionText = "Due to our policy we are not able to process you request. this website have not good rating in mywot";
            //        }
            //    }
            //    else
            //    {
            //        if (SiteAdviceMcafee == null)
            //        {
            //            SiteAdviceMcafee = await _MultiTaskProcess.GetSiteAdviceMcafeeAsync();
            //        }
            //        if (SiteAdviceMcafee != null)
            //        {
            //            if (SiteAdviceMcafee.category.Trim() != "")
            //            {
            //                //Here we can check on mcafee restricted category 
            //                if (SiteAdviceMcafee.category.Trim().ToLower().Contains("porn"))
            //                {
            //                    IsWebsiteRestict = true;
            //                    _MetaTagFromHtml.MetaTagsDataHtml.RestictionText = SiteAdviceMcafee.category.Trim() + ". Due to our policy we are not able to process you request.";
            //                }
            //                else
            //                {
            //                    if (BadKewordList.Count > 0)
            //                    {
            //                        IsWebsiteRestict = true;
            //                        _MetaTagFromHtml.MetaTagsDataHtml.RestictionText = string.Join(",", BadKewordList);
            //                    }
            //                    else
            //                    {
            //                        if (SiteAdviceMcafee.category.Trim() != "untested")
            //                        {
            //                            IsWebsiteForManualCheck = false;
            //                        }
            //                        else
            //                        {
            //                            IsWebsiteForManualCheck = true;
            //                        }
            //                    }
            //                }
            //            }
            //            else
            //            {
            //                if (SiteAdviceMcafee.state == "caution")
            //                {
            //                    IsWebsiteRestict = true;
            //                    _MetaTagFromHtml.MetaTagsDataHtml.RestictionText = "According mcafee siteadvisor this website can be illegal content etc.";
            //                }
            //                if (BadKewordList.Count > 0)
            //                {
            //                    IsWebsiteRestict = true;
            //                    _MetaTagFromHtml.MetaTagsDataHtml.RestictionText = string.Join(",", BadKewordList);
            //                }
            //                else
            //                {
            //                    IsWebsiteForManualCheck = true;
            //                }
            //            }
            //        }
            //        else
            //        {
            //            if (BadKewordList.Count > 0)
            //            {
            //                IsWebsiteRestict = true;
            //                _MetaTagFromHtml.MetaTagsDataHtml.RestictionText = string.Join(",", BadKewordList);
            //            }
            //            else
            //            {
            //                IsWebsiteForManualCheck = true;
            //            }
            //        }
            //    }
            //    if (!IsWebsiteRestict)
            //    {
            //        if (!string.IsNullOrEmpty(_MetaTagFromHtml.MetaTagsDataHtml.MetaTagsData.GoogleAdsenseId))
            //        {
            //            IsWebsiteForManualCheck = false;
            //        }
            //    }
            //}
            //model.IsWebsiteRestict = IsWebsiteRestict;
            //if (!IsWebsiteRestict)
            //{
            //    model.RestictionText = "Currently we are not find any adult content..";
            //}
            //else
            //{
            //    model.RestictionText = _MetaTagFromHtml.MetaTagsDataHtml.RestictionText;
            //}
            //return View(model);

            var response = Request["g-recaptcha-response"];
            const string secret = "6LfSmSAUAAAAAL429cbsvuW9E8zI3n6s-l8CHNNy";
            var client = new WebClient();
            var reply = client.DownloadString(string.Format("https://www.google.com/recaptcha/api/siteverify?secret={0}&response={1}", secret, response));
            var captchaResponse = JsonConvert.DeserializeObject<CaptchaResponse>(reply);
            if (!Convert.ToBoolean(captchaResponse.Success))
            {
                if (captchaResponse.ErrorCodes.Count <= 0) return View();
                var error = captchaResponse.ErrorCodes[0].ToLower();
                switch (error)
                {
                    case ("missing-input-secret"):
                        ViewBag.Message = "The secret parameter is missing.";
                        break;
                    case ("invalid-input-secret"):
                        ViewBag.Message = "The secret parameter is invalid or malformed.";
                        break;

                    case ("missing-input-response"):
                        ViewBag.Message = "The response parameter is missing.";
                        break;
                    case ("invalid-input-response"):
                        ViewBag.Message = "The response parameter is invalid or malformed.";
                        break;

                    default:
                        ViewBag.Message = "Error occured. Please try again";
                        break;
                }
            }
            else
            {
                ViewBag.Message = "Valid";
            }
            return View();
        }

        [Route("website-traffic-estimator", Name = HomeControllerRoute.GetWebsiteTrafficEstimator)]
        public ActionResult WebsiteTrafficEstimator()
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            return View(HomeControllerAction.WebsiteTrafficEstimator);
        }

        [Route("seo-checker", Name = HomeControllerRoute.GetSEOChecker)]
        public ActionResult SEOChecker()
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            return View(HomeControllerAction.SEOChecker);
        }

        [Route("seo-tools", Name = HomeControllerRoute.GetSEOTools)]
        public ActionResult SEOTools()
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            return View(HomeControllerAction.SEOTools);
        }

        [Route("api", Name = HomeControllerRoute.GetAPI)]
        public async Task<ActionResult> API()
        {
            if (CommanUtilities.GetCurrentSubDomain() != "")
            {
                return RedirectToActionPermanent("NotFound", "Error");
            }
            return View(HomeControllerAction.API);
        }
    }
}