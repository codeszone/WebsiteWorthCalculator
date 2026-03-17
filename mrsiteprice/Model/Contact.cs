using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace mrsiteprice.Website.Model
{
    public class Contact
    {
        [Required(ErrorMessage = "Name is require")]
        public string name { get; set; }
        
        [Required(ErrorMessage = "Email is require")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [DataType(DataType.EmailAddress)]
        public string email { get; set; }

        [Required(ErrorMessage = "Subject is require")]
        public string subject { get; set; }

        [Required(ErrorMessage = "Message is require")]
        public string message { get; set; }

        public string IPAddress { get; set; }
        public string ErrorMessg { get; set; }
        public string SucessfullMessg { get; set; }
    }
}