using System;
using mrsiteprice.Model;
using System.Threading.Tasks;
using System.Collections.Generic;
using mrsiteprice.Website.Model;

namespace mrsiteprice.DataAccess
{
    public class SeoMainService
    {
        readonly SeoMainRepository seoMainRepository = new SeoMainRepository();
        //readonly EmailService emailService = new EmailService();

        public Task<MetaTagdetails> SeoMetadetail(string PageName, string FieldName, string FieldId)
        {
            return seoMainRepository.SeoMetadetail(PageName, FieldName, FieldId);
        }

        public Task<SeoMain> GetCompleteSeoInfo(string hostname)
        {
            return seoMainRepository.DomainCompleteInfoByName(hostname);
        }

        public Task<DomainInfo> CheckWebsiteIsExit(string hostname)
        {
            return seoMainRepository.IsHostInfoExits(hostname);
        }

        public Task<DomainInfo> CheckWebsiteIsExitWithOutDot(string hostname)
        {
            return seoMainRepository.IsHostInfoExitsWithOutDot(hostname);
        }

        public Task<bool> HostInfoExitsOrEligibleForUpdate(string hostname)
        {
            return seoMainRepository.IsHostInfoExitsOrEligibleForUpdate(hostname);
        }

        public int SEOMainDataInsert(SeoMain _SeoMain)
        {
            return seoMainRepository.SEOMainDataInsert(_SeoMain);
        }

        public Task<Int64> GetTotalCalWebsite()
        {
            return seoMainRepository.GetTotalCalWebsite();
        }

        public Dictionary<string, string> SiteMapAllHostName()
        {
            return seoMainRepository.SiteMapAllHostName();
        }

        public Task<List<SeoWebsitesData>> GetDimainDataByFilter(int Page_Index, int Page_Count, int Flag, string Ip, string Country, string Region, string City)
        {
            return seoMainRepository.GetDimainDataByFilter(Page_Index, Page_Count, Flag, Ip, Country, Region, City);
        }

        public Task<List<SeoWebsitesData>> GetDomainByExtension(string extension, int Page_Index, int Page_Count, int Flag, string IP, string Country, string Region, string City)
        {
            return seoMainRepository.GetDomainByExtension(extension, Page_Index, Page_Count, Flag, IP, Country, Region, City);
        }

        public static void SendExcepToDB(string IP_Address, string Exep_Url, Exception exdb, string errorLocation)
        {
            SeoMainRepository obj = new SeoMainRepository();
            obj.InsertExceptionInToDB(IP_Address, Exep_Url, exdb, errorLocation);
        }

        public static void SendExcepToDB(string IP_Address, string Exep_Url, string errorLocation)
        {
            SeoMainRepository obj = new SeoMainRepository();
            obj.InsertInToDBTest(IP_Address, Exep_Url, errorLocation);
        }

        public static void InsertImageToolName(string domain, string ToolName)
        {
            SeoMainRepository obj = new SeoMainRepository();
            obj.InsertImageToolName(domain, ToolName);
        }

        public void DomainTracking(string domain, string RestrictionText, int tag)
        {
            SeoMainRepository obj = new SeoMainRepository();
            obj.DomainTracking(domain, RestrictionText, tag);
        }

        public Task<List<string>> IsCheckBadKeywordHave(string html)
        {
            return seoMainRepository.IsCheckBadKeywordHave(html);
        }

        public void SaveProcess(int ProcessID, string ProcessName, string DomainName)
        {
            SeoMainRepository obj = new SeoMainRepository();
            obj.SaveProcess(ProcessID, ProcessName, DomainName);
        }

        public BlockService BlockServiceGetByClientIP(string ClientIPAddress)
        {
            return seoMainRepository.BlockServiceGetByClientIP(ClientIPAddress);
        }

        public void SaveContactInfo(Contact model)
        {
            SeoMainRepository obj = new SeoMainRepository();
            obj.SaveContactInfo(model);
        }

        public void SaveNewsletter(Newsletter model)
        {
            SeoMainRepository obj = new SeoMainRepository();
            obj.SaveNewsletter(model);
        }
        //public int UpdateImagePath(SeoMain _SeoMain)
        //{
        //    return seoMainRepository.SEOMainDataInsert(_SeoMain);
        //}
    }
}