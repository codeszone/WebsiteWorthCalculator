using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using System.Text;
using System.Xml.Linq;
using MrSitePrice.Net8.Constants;

namespace MrSitePrice.Net8.Services.BrowserConfig
{
    public interface IBrowserConfigService
    {
        string GetBrowserConfigXml();
    }

    public class BrowserConfigService : IBrowserConfigService
    {
        private readonly IUrlHelper _urlHelper;

        public BrowserConfigService(IUrlHelper urlHelper)
        {
            _urlHelper = urlHelper;
        }

        public string GetBrowserConfigXml()
        {
            string square70x70logoUrl = _urlHelper.Content("~/content/icons/mstile-70x70.png");
            string square150x150logoUrl = _urlHelper.Content("~/content/icons/mstile-150x150.png");
            string square310x310logoUrl = _urlHelper.Content("~/content/icons/mstile-310x310.png");
            string wide310x150logoUrl = _urlHelper.Content("~/content/icons/mstile-310x150.png");
            string tileColour = "#1E1E1E";
            int frequency = 1440;
            int cycle = 1;

            XDocument document = new XDocument(
                new XElement("browserconfig",
                    new XElement("msapplication",
                        new XElement("tile",
                            new XElement("square70x70logo",
                                new XAttribute("src", square70x70logoUrl)),
                            new XElement("square150x150logo",
                                new XAttribute("src", square150x150logoUrl)),
                            new XElement("square310x310logo",
                                new XAttribute("src", square310x310logoUrl)),
                            new XElement("wide310x150logo",
                                new XAttribute("src", wide310x150logoUrl)),
                            new XElement("TileColor", tileColour)),
                        new XElement("notification",
                            new XElement("polling-uri",
                                new XAttribute("src", GetTileUrl(1))),
                            new XElement("polling-uri2",
                                new XAttribute("src", GetTileUrl(2))),
                            new XElement("polling-uri3",
                                new XAttribute("src", GetTileUrl(3))),
                            new XElement("polling-uri4",
                                new XAttribute("src", GetTileUrl(4))),
                            new XElement("polling-uri5",
                                new XAttribute("src", GetTileUrl(5))),
                            new XElement("frequency", frequency),
                            new XElement("cycle", cycle)))));

            return document.ToString();
        }

        private string GetTileUrl(int feedEntry)
        {
            return string.Format(
                "http://notifications.buildmypinnedsite.com/?feed={0}&amp;id={1}",
                _urlHelper.RouteUrl(HomeControllerRoute.GetFeed),
                feedEntry);
        }
    }
}