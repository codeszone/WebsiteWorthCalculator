using Whois;
using System.Collections;

namespace mrsiteprice.UtillityLibrary
{
    public class Whois
    {
        public WhoisData WhoisStats(string HostName)
        {
            WhoisData _WhoisData = new WhoisData();
            var statistics = new WhoisLookup().Lookup(HostName);
            _WhoisData.Created = statistics.Registered.ToString();
            _WhoisData.Domain = statistics.DomainName.Value;
            _WhoisData.Server = statistics.WhoisServer.Value;

            ArrayList _ArrayList = new ArrayList();
            //foreach (var item in statistics.)
            //{
            //    if (!CommanUtilities.ContainsUnicodeCharacter(item.ToString()))
            //    {
            //        if (!string.IsNullOrEmpty(item.ToString().Trim()))
            //        {
            //            _ArrayList.Add(item.ToString());
            //        }
            //    }
            //}
            _WhoisData.Text = _ArrayList;
            return _WhoisData;
        }        
    }

    public class WhoisData
    {
        public string Created { get; set; }
        public string Domain { get; set; }
        public string Server { get; set; }
        public ArrayList Text { get; set; }
    }
}