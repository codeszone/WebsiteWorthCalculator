using Microsoft.AspNetCore.Mvc;
using System.Text;
using MrSitePrice.Net8.Models;
using MrSitePrice.Net8.Constants;

namespace MrSitePrice.Net8.Services.Sitemap
{
    public interface ISitemapService
    {
        Task<string> GetSitemapXml(int? index = null);
    }

    public class SitemapNode
    {
        public string? Url { get; set; }
        public DateTime? LastModified { get; set; }
    }

    public class SitemapService : ISitemapService
    {
        private readonly IUrlHelper _urlHelper;

        public SitemapService(IUrlHelper urlHelper)
        {
            _urlHelper = urlHelper;
        }

        public async Task<string> GetSitemapXml(int? index = null)
        {
            // Simple implementation for now, can be expanded to match the original complexity
            var nodes = GetSitemapNodes();
            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            sb.AppendLine("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">");
            foreach (var node in nodes)
            {
                sb.AppendLine("  <url>");
                sb.AppendLine($"    <loc>{node.Url}</loc>");
                sb.AppendLine("  </url>");
            }
            sb.AppendLine("</urlset>");
            return await Task.FromResult(sb.ToString());
        }

        private List<SitemapNode> GetSitemapNodes()
        {
            var nodes = new List<SitemapNode>();
            nodes.Add(new SitemapNode { Url = _urlHelper.RouteUrl(HomeControllerRoute.GetIndex) });
            // Add more nodes here
            return nodes;
        }
    }
}