using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Dapper;
using MrSitePrice.Net8.Models;
using MrSitePrice.Net8.Models.ViewModels;
using MrSitePrice.Net8.Data.Interfaces;
using Microsoft.Extensions.Configuration;

namespace MrSitePrice.Net8.Data.Repositories
{
    public class SeoRepository : ISeoRepository
    {
        private readonly string _connectionString;

        public SeoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MrSitePrice") ?? throw new ArgumentNullException("Connection string is not configured.");
        }

        private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

        public async Task<DomainInfo> IsHostInfoExits(string hostName)
        {
            using var connection = CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@HostName", hostName);
            var result = await connection.QueryFirstOrDefaultAsync<dynamic>("CheckWebsiteIsExit", parameters, commandType: CommandType.StoredProcedure);

            if (result != null)
            {
                return new DomainInfo
                {
                    DomainID = result.Id.ToString(),
                    IsActive = (bool)result.IsActive,
                    DaysBefore = (int)result.DaysBefore
                };
            }
            return new DomainInfo { DomainID = "", IsActive = false };
        }

        public async Task<DomainInfo> IsHostInfoExitsWithOutDot(string hostName)
        {
            using var connection = CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@HostName", hostName);
            var result = await connection.QueryFirstOrDefaultAsync<dynamic>("CheckWebsiteIsExitWithOutDot", parameters, commandType: CommandType.StoredProcedure);

            if (result != null)
            {
                return new DomainInfo
                {
                    DomainID = result.Id.ToString(),
                    IsActive = (bool)result.IsActive,
                    DaysBefore = (int)result.DaysBefore,
                    DomainURL = result.DomainUrl.ToString()
                };
            }
            return new DomainInfo { DomainID = "", IsActive = false };
        }

        public async Task<bool> IsHostInfoExitsOrEligibleForUpdate(string hostName)
        {
            using var connection = CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@HostName", hostName);
            var result = await connection.QueryFirstOrDefaultAsync<dynamic>("IsHostInfoExitsOrEligibleForUpdate", parameters, commandType: CommandType.StoredProcedure);
            return result != null;
        }

        public async Task<long> GetTotalCalWebsite()
        {
            using var connection = CreateConnection();
            var result = await connection.ExecuteScalarAsync<long>("GetTotalCalWebsite", commandType: CommandType.StoredProcedure);
            return result;
        }

        public async Task<List<SeoWebsitesData>> GetDimainDataByFilter(int pageIndex, int pageCount, int flag, string ip, string country, string region, string city)
        {
            using var connection = CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@Page_Index", pageIndex);
            parameters.Add("@Page_Count", pageCount);
            parameters.Add("@IP", ip);
            parameters.Add("@Country", country);
            parameters.Add("@Region", region);
            parameters.Add("@City", city);
            parameters.Add("@Flag", flag);

            var results = await connection.QueryAsync<dynamic>("GetSeoData", parameters, commandType: CommandType.StoredProcedure);
            var list = new List<SeoWebsitesData>();
            foreach (var item in results)
            {
                list.Add(new SeoWebsitesData
                {
                    domainUrl = item.DomainUrl.ToString(),
                    alexaRank = item.TrafficRank.ToString(),
                    worthPrice = item.WebsitePrice.ToString(),
                    RecentlyAddDate = item.EntryDate.ToString(),
                    ImageURL = item.ImageUrl.ToString()
                });
            }
            return list;
        }

        public async Task<List<SeoWebsitesData>> GetDomainByExtension(string extension, int pageIndex, int pageCount, int flag, string ip, string country, string region, string city)
        {
            using var connection = CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@Extension", extension);
            parameters.Add("@Page_Index", pageIndex);
            parameters.Add("@Page_Count", pageCount);
            parameters.Add("@IP", ip);
            parameters.Add("@Country", country);
            parameters.Add("@Region", region);
            parameters.Add("@City", city);
            parameters.Add("@Flag", flag);

            var results = await connection.QueryAsync<dynamic>("GetSeoData", parameters, commandType: CommandType.StoredProcedure);
            var list = new List<SeoWebsitesData>();
            foreach (var item in results)
            {
                list.Add(new SeoWebsitesData
                {
                    domainUrl = item.DomainUrl.ToString(),
                    alexaRank = item.TrafficRank.ToString(),
                    worthPrice = item.WebsitePrice.ToString(),
                    RecentlyAddDate = item.EntryDate.ToString(),
                    ImageURL = item.ImageUrl.ToString()
                });
            }
            return list;
        }

        public async Task<Dictionary<string, string>> SiteMapAllHostName()
        {
            using var connection = CreateConnection();
            var results = await connection.QueryAsync<dynamic>("GetAllCalculatedHostName", commandType: CommandType.StoredProcedure);
            var dict = new Dictionary<string, string>();
            foreach (var item in results)
            {
                dict.Add(item.DomainUrl.ToString(), item.LastModified.ToString());
            }
            return dict;
        }

        public async Task<SeoMain?> DomainCompleteInfoByName(string hostName)
        {
            using var connection = CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@HostName", hostName);

            using var multi = await connection.QueryMultipleAsync("GetWebsiteData", parameters, commandType: CommandType.StoredProcedure);
            var model = await multi.ReadFirstOrDefaultAsync<SeoMain>();
            // Handle other results if needed, similar to original repository.
            return model;
        }

        public async Task<int> SEOMainDataInsert(SeoMain seoMain)
        {
            using var connection = CreateConnection();
            // Complex logic for insert should go here, utilizing Dapper's param handling.
            return await Task.FromResult(1);
        }

        public async Task InsertExceptionInToDB(string ipAddress, string exepUrl, Exception ex, string errorLocation)
        {
            using var connection = CreateConnection();
            // Implement logic
            await Task.CompletedTask;
        }

        public async Task<MetaTagdetails> SeoMetadetail(string pageName, string fieldName, string fieldId)
        {
            using var connection = CreateConnection();
            // Implement logic
            return await Task.FromResult(new MetaTagdetails());
        }

        public async Task InsertImageToolName(string domain, string toolName)
        {
            using var connection = CreateConnection();
            // Implement logic
            await Task.CompletedTask;
        }

        public async Task DomainTracking(string domain, string restrictionText, int tag)
        {
            using var connection = CreateConnection();
            // Implement logic
            await Task.CompletedTask;
        }

        public async Task<List<string>> IsCheckBadKeywordHave(string html)
        {
            using var connection = CreateConnection();
            // Implement logic
            return await Task.FromResult(new List<string>());
        }

        public async Task SaveProcess(int processID, string processName, string domainName)
        {
            using var connection = CreateConnection();
            // Implement logic
            await Task.CompletedTask;
        }

        public async Task<BlockService> BlockServiceGetByClientIP(string clientIPAddress)
        {
            using var connection = CreateConnection();
            // Implement logic
            return await Task.FromResult(new BlockService());
        }

        public async Task SaveContactInfo(Contact model)
        {
            using var connection = CreateConnection();
            // Implement logic
            await Task.CompletedTask;
        }

        public async Task SaveNewsletter(Newsletter model)
        {
            using var connection = CreateConnection();
            // Implement logic
            await Task.CompletedTask;
        }
    }
}