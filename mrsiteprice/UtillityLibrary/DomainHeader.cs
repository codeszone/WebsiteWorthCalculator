using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;

namespace mrsiteprice.Website.UtillityLibrary
{
    public class DomainHeader
    {
        public List<string> getHeadersAnalysis(string domainName)
        {
            List<string> _lstHearderDetail = new List<string>();
            HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(domainName);
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            foreach (string headerItem in response.Headers)
            {
                _lstHearderDetail.Add(headerItem + "##" + response.Headers[headerItem]);
            }
            response.Close();
            return _lstHearderDetail;
        }
    }
}