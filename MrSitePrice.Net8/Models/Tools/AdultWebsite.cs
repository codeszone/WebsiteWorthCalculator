using System.ComponentModel.DataAnnotations;

namespace MrSitePrice.Net8.Models.Tools
{
    public class AdultWebsite
    {
        [Required(ErrorMessage = "Please enter domain url")]
        [RegularExpression(@"^[a-zA-Z0-9.-]+([\-\]{1}[a-zA-Z0-9]+)*\.[a-zA-Z]+", ErrorMessage = "Please enter valid domian url")]
        public string? domainUrl { get; set; }

        public bool IsWebsiteRestict { get; set; }

        public string? RestictionText { get; set; }
    }
}