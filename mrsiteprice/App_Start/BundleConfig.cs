namespace mrsiteprice
{
    using System.Web.Optimization;
    using mrsiteprice.Constants;

    public static class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.UseCdn = true;
            AddCss(bundles);
            AddJavaScript(bundles);
        }

        private static void AddCss(BundleCollection bundles)
        {
            bundles.Add(new StyleBundle("~/Content/css").Include("~/Content/bootstrap/site.css").Include("~/Content/site.css"));
            bundles.Add(new StyleBundle("~/Content/fa",ContentDeliveryNetwork.MaxCdn.FontAwesomeUrl).Include("~/Content/fontawesome/site.css"));
        }

        private static void AddJavaScript(BundleCollection bundles)
        {
            Bundle jqueryBundle = new ScriptBundle("~/bundles/jquery", ContentDeliveryNetwork.Google.JQueryUrl).Include("~/Scripts/jquery-{version}.js");
            bundles.Add(jqueryBundle);
            Bundle jqueryValidateBundle = new ScriptBundle("~/bundles/jqueryval",ContentDeliveryNetwork.Microsoft.JQueryValidateUrl).Include("~/Scripts/jquery.validate*");
            bundles.Add(jqueryValidateBundle);
            Bundle jqueryValidateUnobtrusiveBundle = new ScriptBundle("~/bundles/jqueryvalunobtrusive",ContentDeliveryNetwork.Microsoft.JQueryValidateUnobtrusiveUrl)                .Include("~/Scripts/jquery.validate*");
            bundles.Add(jqueryValidateUnobtrusiveBundle);
            Bundle modernizrBundle = new ScriptBundle("~/bundles/modernizr",ContentDeliveryNetwork.Microsoft.ModernizrUrl).Include("~/Scripts/modernizr-*");
            bundles.Add(modernizrBundle);
            Bundle bootstrapBundle = new ScriptBundle("~/bundles/bootstrap",ContentDeliveryNetwork.Microsoft.BootstrapUrl).Include("~/Scripts/bootstrap.js");
            bundles.Add(bootstrapBundle);
            Bundle failoverCoreBundle = new ScriptBundle("~/bundles/site").Include("~/Scripts/Fallback/styles.js").Include("~/Scripts/Fallback/scripts.js").Include("~/Scripts/site.js");
            bundles.Add(failoverCoreBundle);
        }
    }
}
