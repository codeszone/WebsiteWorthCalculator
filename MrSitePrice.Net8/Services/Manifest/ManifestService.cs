using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Nodes;
using MrSitePrice.Net8.Constants;

namespace MrSitePrice.Net8.Services.Manifest
{
    public interface IManifestService
    {
        string GetManifestJson();
    }

    public class ManifestService : IManifestService
    {
        private readonly IUrlHelper _urlHelper;

        public ManifestService(IUrlHelper urlHelper)
        {
            _urlHelper = urlHelper;
        }

        public string GetManifestJson()
        {
            var document = new JsonObject
            {
                ["short_name"] = Application.ShortName,
                ["name"] = Application.Name,
                ["icons"] = new JsonArray(
                    GetIconJsonObject("~/content/icons/android-chrome-36x36.png", "36x36", "image/png", "0.75"),
                    GetIconJsonObject("~/content/icons/android-chrome-48x48.png", "48x48", "image/png", "1.0"),
                    GetIconJsonObject("~/content/icons/android-chrome-72x72.png", "72x72", "image/png", "1.5"),
                    GetIconJsonObject("~/content/icons/android-chrome-96x96.png", "96x96", "image/png", "2.0"),
                    GetIconJsonObject("~/content/icons/android-chrome-144x144.png", "144x144", "image/png", "3.0"),
                    GetIconJsonObject("~/content/icons/android-chrome-192x192.png", "192x192", "image/png", "4.0")
                )
            };

            return JsonSerializer.Serialize(document, new JsonSerializerOptions { WriteIndented = true });
        }

        private JsonObject GetIconJsonObject(string iconPath, string sizes, string type, string density)
        {
            return new JsonObject
            {
                ["src"] = _urlHelper.Content(iconPath),
                ["sizes"] = sizes,
                ["type"] = type,
                ["density"] = density
            };
        }
    }
}