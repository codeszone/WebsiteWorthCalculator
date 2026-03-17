using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace mrsiteprice.Website.Model
{
    public class DomainInfo
    {
        public string DomainID { get; set; }
        public string DomainURL { get; set; }
        public bool IsActive { get; set; }
        public int DaysBefore { get; set; }
    }
}