namespace mrsiteprice.Services
{
    using System.Text;
    using System.Web.Mvc;
    using Boilerplate.Web.Mvc;
    using mrsiteprice.Constants;

    public sealed class RobotsService : IRobotsService
    {
        private readonly UrlHelper urlHelper;

        public RobotsService(UrlHelper urlHelper)
        {
            this.urlHelper = urlHelper;
        }

        public string GetRobotsText()
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.AppendLine("user-agent: *");
            stringBuilder.AppendLine("disallow: /error/");
            stringBuilder.AppendLine("disallow: /calculate-site/");
            stringBuilder.AppendLine("disallow: /policy-warning/");
            stringBuilder.Append("sitemap: ");
            //stringBuilder.AppendLine(this.urlHelper.AbsoluteRouteUrl(HomeControllerRoute.GetSitemapXml).TrimEnd('/'));
            stringBuilder.AppendLine("http://www.mrsiteprice.com/sitemap.xml");
            return stringBuilder.ToString();
        }
    }
}