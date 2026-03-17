using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace mrsiteprice.Website.Model
{
    public class PagedList<T>
    {
        public List<T> Content { get; set; }
        public Int32 PageIndex { get; set; }
        public Int32 PageSize { get; set; }
        public int TotalRows { get; set; }

        public int TotalPages
        {
            get { return (int)Math.Ceiling((decimal)TotalRows / PageSize); }
        }
    }
}