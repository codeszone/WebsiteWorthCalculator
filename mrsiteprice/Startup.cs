[assembly: Microsoft.Owin.OwinStartup(typeof(mrsiteprice.Startup))]

namespace mrsiteprice
{
    using System.Web.Mvc;
    using NWebsec.Owin;
    using Owin;

    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureContainer(app);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            app.MapSignalR();
        }
    }
}
