using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Xml.Linq;
using MrSitePrice.Net8.Constants;

namespace MrSitePrice.Net8.Services.OpenSearch
{
    public interface IOpenSearchService
    {
        string GetOpenSearchXml();
    }

    public sealed class OpenSearchService : IOpenSearchService
    {
        private readonly IUrlHelper _urlHelper;

        public OpenSearchService(IUrlHelper urlHelper)
        {
            _urlHelper = urlHelper;
        }

        public string GetOpenSearchXml()
        {
            string shortName = "Search";
            string description = "Search the " + Application.Name + " Site";

            string searchUrl = _urlHelper.RouteUrl(
                HomeControllerRoute.GetSearch,
                new { query = "{searchTerms}" }) ?? string.Empty;

            string searchFormUrl = _urlHelper.RouteUrl(HomeControllerRoute.GetIndex) ?? string.Empty;

            string favicon16Url = _urlHelper.Content("~/content/icons/favicon.ico");
            string favicon32Url = _urlHelper.Content("~/content/icons/favicon-32x32.png");
            string favicon96Url = _urlHelper.Content("~/content/icons/favicon-96x96.png");

            XNamespace ns = "http://a9.com/-/spec/opensearch/1.1";
            XDocument document = new XDocument(
                new XElement(
                    ns + "OpenSearchDescription",
                    new XElement(ns + "ShortName", shortName),
                    new XElement(ns + "Description", description),
                    new XElement(
                        ns + "Url",
                        new XAttribute("type", "text/html"),
                        new XAttribute("method", "get"),
                        new XAttribute("template", searchUrl)),
                    new XElement(
                        ns + "Image",
                        favicon16Url,
                        new XAttribute("height", "16"),
                        new XAttribute("width", "16"),
                        new XAttribute("type", "image/x-icon")),
                    new XElement(
                        ns + "Image",
                        favicon32Url,
                        new XAttribute("height", "32"),
                        new XAttribute("width", "32"),
                        new XAttribute("type", "image/png")),
                    new XElement(
                        ns + "Image",
                        favicon96Url,
                        new XAttribute("height", "96"),
                        new XAttribute("width", "96"),
                        new XAttribute("type", "image/png")),
                    new XElement(ns + "InputEncoding", "UTF-8"),
                    new XElement(ns + "SearchForm", searchFormUrl)));

            return document.ToString();
        }
    }
}