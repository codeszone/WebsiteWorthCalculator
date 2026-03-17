using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace mrsiteprice.Website.Model
{
    public class Newsletter
    {
        [Required(ErrorMessage = "Please enter email address")]
        [EmailAddress(ErrorMessage = "Please enter valid email address")]
        public string newsletter_email { get; set; }        
        public string SucessfullMessg { get; set; }
        public string IPAddress { get; set; }
    }
}