using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace mrsiteprice.Website.Model.ViewModel
{
    public class SeoWebsitesDataPagingViewModel
    {
        public PagedList<SeoWebsitesData> PagedListObj { get; set; }
        public Pager Pager { get; set; }
        public string ParamValue { get; set; }
    }
}