using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace MrSitePrice.Net8.Services.Robots
{
    public interface IRobotsService
    {
        string GetRobotsText();
    }

    public sealed class RobotsService : IRobotsService
    {
        private readonly IUrlHelper _urlHelper;

        public RobotsService(IUrlHelper urlHelper)
        {
            _urlHelper = urlHelper;
        }

        public string GetRobotsText()
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.AppendLine("user-agent: *");
            stringBuilder.AppendLine("disallow: /error/");
            stringBuilder.AppendLine("disallow: /calculate-site/");
            stringBuilder.AppendLine("disallow: /policy-warning/");
            stringBuilder.Append("sitemap: ");
            stringBuilder.AppendLine("http://www.mrsiteprice.com/sitemap.xml");
            return stringBuilder.ToString();
        }
    }
}