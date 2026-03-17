using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace mrsiteprice.Website.Model
{
    public class MetaTagdetails
    {
        public string title { get; set; }
        public string decs { get; set; }
        [AllowHtml]
        public string footerDivContent { get; set; }
        [AllowHtml]
        public string mainDivContent { get; set; }
    }
}