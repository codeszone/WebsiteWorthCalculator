using System.Web.Mvc;
using System.Web.Routing;
using mrsiteprice.Attributes;

namespace mrsiteprice
{
    public static class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.AppendTrailingSlash = true;
            routes.LowercaseUrls = true;
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.IgnoreRoute("Content/{*pathInfo}");
            routes.IgnoreRoute("Scripts/{*pathInfo}");
            routes.IgnoreRoute("Error/Forbidden.html");
            routes.IgnoreRoute("Error/GatewayTimeout.html");
            routes.IgnoreRoute("Error/ServiceUnavailable.html");
            routes.IgnoreRoute("humans.txt");            
            routes.MapMvcAttributeRoutes();

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional });
        }
    }
}
