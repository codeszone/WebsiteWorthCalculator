using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using mrsiteprice.Website.Model;

namespace mrsiteprice.Model.Tools
{
    public class AdultWebsite
    {
        [Required(ErrorMessage = "Please enter domain url")]
        [RegularExpression(@"^[a-zA-Z0-9.-]+([\-\]{1}[a-zA-Z0-9]+)*\.[a-zA-Z]+", ErrorMessage = "Please enter valid domian url")]
        public string domainUrl { get; set; }

        public bool IsWebsiteRestict { get; set; }

        public string RestictionText { get; set; }
    }
}