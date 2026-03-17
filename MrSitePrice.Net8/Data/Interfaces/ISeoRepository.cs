using System.Collections.Generic;
using System.Threading.Tasks;
using MrSitePrice.Net8.Models;
using MrSitePrice.Net8.Models.ViewModels;

namespace MrSitePrice.Net8.Data.Interfaces
{
    public interface ISeoRepository
    {
        Task<DomainInfo> IsHostInfoExits(string hostName);
        Task<DomainInfo> IsHostInfoExitsWithOutDot(string hostName);
        Task<bool> IsHostInfoExitsOrEligibleForUpdate(string hostName);
        Task<long> GetTotalCalWebsite();
        Task<List<SeoWebsitesData>> GetDimainDataByFilter(int pageIndex, int pageCount, int flag, string ip, string country, string region, string city);
        Task<List<SeoWebsitesData>> GetDomainByExtension(string extension, int pageIndex, int pageCount, int flag, string ip, string country, string region, string city);
        Task<Dictionary<string, string>> SiteMapAllHostName();
        Task<SeoMain?> DomainCompleteInfoByName(string hostName);
        Task<int> SEOMainDataInsert(SeoMain seoMain);
        Task InsertExceptionInToDB(string ipAddress, string exepUrl, Exception ex, string errorLocation);
        Task<MetaTagdetails> SeoMetadetail(string pageName, string fieldName, string fieldId);
        Task InsertImageToolName(string domain, string toolName);
        Task DomainTracking(string domain, string restrictionText, int tag);
        Task<List<string>> IsCheckBadKeywordHave(string html);
        Task SaveProcess(int processID, string processName, string domainName);
        Task<BlockService> BlockServiceGetByClientIP(string clientIPAddress);
        Task SaveContactInfo(Contact model);
        Task SaveNewsletter(Newsletter model);
    }
}