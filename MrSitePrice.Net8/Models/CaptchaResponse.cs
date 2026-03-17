using System.Text.Json.Serialization;

namespace MrSitePrice.Net8.Models
{
    public class CaptchaResponse
    {
        [JsonPropertyName("success")]
        public string? Success { get; set; }

        [JsonPropertyName("error-codes")]
        public List<string>? ErrorCodes { get; set; }
    }
}