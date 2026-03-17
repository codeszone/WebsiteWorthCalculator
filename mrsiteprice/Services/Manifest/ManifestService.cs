namespace mrsiteprice.Services
{
    using System.Web.Mvc;
    using Boilerplate.Web.Mvc;
    using mrsiteprice.Constants;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class ManifestService : IManifestService
    {
        private readonly UrlHelper urlHelper;

        public ManifestService(UrlHelper urlHelper)
        {
            this.urlHelper = urlHelper;
        }

        public string GetManifestJson()
        {
            JObject document = new JObject(
                new JProperty("short_name", Application.ShortName),
                new JProperty("name", Application.Name),
                new JProperty("icons",
                    new JArray(
                        GetIconJObject("~/content/icons/android-chrome-36x36.png", "36x36", "image/png", "0.75"),
                        GetIconJObject("~/content/icons/android-chrome-48x48.png", "48x48", "image/png", "1.0"),
                        GetIconJObject("~/content/icons/android-chrome-72x72.png", "72x72", "image/png", "1.5"),
                        GetIconJObject("~/content/icons/android-chrome-96x96.png", "96x96", "image/png", "2.0"),
                        GetIconJObject("~/content/icons/android-chrome-144x144.png", "144x144", "image/png", "3.0"),
                        GetIconJObject("~/content/icons/android-chrome-192x192.png", "192x192", "image/png", "4.0"))));

            return document.ToString(Formatting.Indented);
        }

        private JObject GetIconJObject(string iconPath, string sizes, string type, string density)
        {
            return new JObject(
                new JProperty("src", this.urlHelper.Content(iconPath)),
                new JProperty("sizes", sizes),
                new JProperty("type", type),
                new JProperty("density", density));
        }
    }
}
