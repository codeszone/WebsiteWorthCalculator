using System;
using System.Data;
using mrsiteprice.Model;
using System.Collections;
using System.Configuration;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Collections.Generic;
using mrsiteprice.UtillityLibrary;
using System.Linq;
using mrsiteprice.Website.UtillityLibrary;
using mrsiteprice.Constants;
using mrsiteprice.Website.Model;

namespace mrsiteprice.DataAccess
{
    public class SeoMainRepository
    {
        string asyncConnectionString = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["mrsiteprice"].ConnectionString) { AsynchronousProcessing = true }.ToString();
        //string asyncConnectionString = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["mrsiteprice"].ConnectionString).ToString();
        public Task<DomainInfo> IsHostInfoExits(string HostName)
        {
            var connection = new SqlConnection(asyncConnectionString);
            connection.Open();
            var command = new SqlCommand("CheckWebsiteIsExit", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            SqlParameter i_Page_Index = command.Parameters.Add("@HostName", SqlDbType.NVarChar);
            i_Page_Index.Direction = ParameterDirection.Input;
            i_Page_Index.Value = HostName;

            var readerTask = Task<SqlDataReader>.Factory.FromAsync(command.BeginExecuteReader, command.EndExecuteReader, null);
            return readerTask.ContinueWith(t =>
            {
                DomainInfo model = new DomainInfo();
                var reader = t.Result;
                try
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            model.DomainID = reader["Id"].ToString();
                            model.IsActive = Convert.ToBoolean(reader["IsActive"]);
                            model.DaysBefore = Convert.ToInt32(reader["DaysBefore"]);
                        }
                    }
                    else
                    {
                        model.DomainID = "";
                        model.IsActive = false;
                    }
                    return model;
                }
                finally
                {
                    reader.Dispose();
                    command.Dispose();
                    connection.Dispose();
                }
            });
        }
        public Task<DomainInfo> IsHostInfoExitsWithOutDot(string HostName)
        {
            var connection = new SqlConnection(asyncConnectionString);
            connection.Open();
            var command = new SqlCommand("CheckWebsiteIsExitWithOutDot", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            SqlParameter i_Page_Index = command.Parameters.Add("@HostName", SqlDbType.NVarChar);
            i_Page_Index.Direction = ParameterDirection.Input;
            i_Page_Index.Value = HostName;

            var readerTask = Task<SqlDataReader>.Factory.FromAsync(command.BeginExecuteReader, command.EndExecuteReader, null);
            return readerTask.ContinueWith(t =>
            {
                DomainInfo model = new DomainInfo();
                var reader = t.Result;
                try
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            model.DomainID = reader["Id"].ToString();
                            model.IsActive = Convert.ToBoolean(reader["IsActive"]);
                            model.DaysBefore = Convert.ToInt32(reader["DaysBefore"]);
                            model.DomainURL = reader["DomainUrl"].ToString();
                        }
                    }
                    else
                    {
                        model.DomainID = "";
                        model.IsActive = false;
                    }
                    return model;
                }
                finally
                {
                    reader.Dispose();
                    command.Dispose();
                    connection.Dispose();
                }
            });
        }
        public Task<bool> IsHostInfoExitsOrEligibleForUpdate(string HostName)
        {
            var connection = new SqlConnection(asyncConnectionString);
            connection.Open();
            var command = new SqlCommand("IsHostInfoExitsOrEligibleForUpdate", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            SqlParameter i_Page_Index = command.Parameters.Add("@HostName", SqlDbType.NVarChar);
            i_Page_Index.Direction = ParameterDirection.Input;
            i_Page_Index.Value = HostName;

            var readerTask = Task<SqlDataReader>.Factory.FromAsync(command.BeginExecuteReader, command.EndExecuteReader, null);
            return readerTask.ContinueWith(t =>
            {
                var reader = t.Result;
                try
                {
                    if (reader.HasRows)
                    {
                        return true;
                    }
                    return true;
                }
                finally
                {
                    reader.Dispose();
                    command.Dispose();
                    connection.Dispose();
                }
            });
        }
        public Task<Int64> GetTotalCalWebsite()
        {
            var connection = new SqlConnection(asyncConnectionString);
            connection.Open();
            var command = new SqlCommand("GetTotalCalWebsite", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            var readerTask = Task<SqlDataReader>.Factory.FromAsync(command.BeginExecuteReader, command.EndExecuteReader, null);
            return readerTask.ContinueWith(t =>
            {
                var reader = t.Result;
                try
                {
                    while (reader.Read())
                    {
                        return Convert.ToInt64(reader["TotalCalSite"]);
                    }
                    return 0;
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.ToString());
                }
                finally
                {
                    reader.Dispose();
                    command.Dispose();
                    connection.Dispose();
                }
            });
        }
        public Task<List<SeoWebsitesData>> GetDimainDataByFilter(int Page_Index, int Page_Count, int Flag, string IP, string Country, string Region, string City)
        {
            var connection = new SqlConnection(asyncConnectionString);
            connection.Open();
            var command = new SqlCommand("GetSeoData", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            SqlParameter i_Page_Index = command.Parameters.Add("@Page_Index", SqlDbType.Int);
            i_Page_Index.Direction = ParameterDirection.Input;
            i_Page_Index.Value = Page_Index;

            SqlParameter i_Page_Count = command.Parameters.Add("@Page_Count", SqlDbType.Int);
            i_Page_Count.Direction = ParameterDirection.Input;
            i_Page_Count.Value = Page_Count;

            SqlParameter i_IP = command.Parameters.Add("@IP", SqlDbType.NVarChar);
            i_IP.Direction = ParameterDirection.Input;
            i_IP.Value = IP;

            SqlParameter i_Country = command.Parameters.Add("@Country", SqlDbType.NVarChar);
            i_Country.Direction = ParameterDirection.Input;
            i_Country.Value = Country;

            SqlParameter i_Region = command.Parameters.Add("@Region", SqlDbType.NVarChar);
            i_Region.Direction = ParameterDirection.Input;
            i_Region.Value = Region;

            SqlParameter i_City = command.Parameters.Add("@City", SqlDbType.NVarChar);
            i_City.Direction = ParameterDirection.Input;
            i_City.Value = City;

            SqlParameter i_Flag = command.Parameters.Add("@Flag", SqlDbType.NVarChar);
            i_Flag.Direction = ParameterDirection.Input;
            i_Flag.Value = Flag;

            List<SeoWebsitesData> _lstSeoWebsitesData = new List<SeoWebsitesData>();
            var readerTask = Task<SqlDataReader>.Factory.FromAsync(command.BeginExecuteReader, command.EndExecuteReader, null);
            return readerTask.ContinueWith(t =>
            {
                var reader = t.Result;
                try
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            SeoWebsitesData _SeoWebsitesData = new SeoWebsitesData();
                            _SeoWebsitesData.domainUrl = reader["DomainUrl"].ToString();
                            _SeoWebsitesData.alexaRank = reader["TrafficRank"].ToString();
                            _SeoWebsitesData.worthPrice = reader["WebsitePrice"].ToString();
                            _SeoWebsitesData.RecentlyAddDate = reader["EntryDateSort"].ToString();
                            _SeoWebsitesData.RecentlyAddDate = reader["EntryDate"].ToString();
                            _SeoWebsitesData.ImageURL = reader["ImageUrl"].ToString();
                            _lstSeoWebsitesData.Add(_SeoWebsitesData);
                        }
                    }
                    return _lstSeoWebsitesData;
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB("", "Show Save data", ex, "MultiTaskProcess GetCompleteSeoInfoByHostName");
                    throw new ApplicationException(ex.ToString());
                }
                finally
                {
                    reader.Dispose();
                    command.Dispose();
                    connection.Dispose();
                }
            });
        }
        public Task<List<SeoWebsitesData>> GetDomainByExtension(string extension, int Page_Index, int Page_Count, int Flag, string IP, string Country, string Region, string City)
        {
            var connection = new SqlConnection(asyncConnectionString);
            connection.Open();
            var command = new SqlCommand("GetSeoData", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            SqlParameter i_Page_Index = command.Parameters.Add("@Page_Index", SqlDbType.Int);
            i_Page_Index.Direction = ParameterDirection.Input;
            i_Page_Index.Value = Page_Index;

            SqlParameter i_Page_Count = command.Parameters.Add("@Page_Count", SqlDbType.Int);
            i_Page_Count.Direction = ParameterDirection.Input;
            i_Page_Count.Value = Page_Count;

            SqlParameter i_IP = command.Parameters.Add("@IP", SqlDbType.NVarChar);
            i_IP.Direction = ParameterDirection.Input;
            i_IP.Value = IP;

            SqlParameter i_Country = command.Parameters.Add("@Country", SqlDbType.NVarChar);
            i_Country.Direction = ParameterDirection.Input;
            i_Country.Value = Country;

            SqlParameter i_Region = command.Parameters.Add("@Region", SqlDbType.NVarChar);
            i_Region.Direction = ParameterDirection.Input;
            i_Region.Value = Region;

            SqlParameter i_City = command.Parameters.Add("@City", SqlDbType.NVarChar);
            i_City.Direction = ParameterDirection.Input;
            i_City.Value = City;

            SqlParameter i_Flag = command.Parameters.Add("@Flag", SqlDbType.NVarChar);
            i_Flag.Direction = ParameterDirection.Input;
            i_Flag.Value = Flag;

            SqlParameter i_DomainURL = command.Parameters.Add("@Extension", SqlDbType.NVarChar);
            i_DomainURL.Direction = ParameterDirection.Input;
            i_DomainURL.Value = extension;

            List<SeoWebsitesData> _lstSeoWebsitesData = new List<SeoWebsitesData>();
            var readerTask = Task<SqlDataReader>.Factory.FromAsync(command.BeginExecuteReader, command.EndExecuteReader, null);
            return readerTask.ContinueWith(t =>
            {
                var reader = t.Result;
                try
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            SeoWebsitesData _SeoWebsitesData = new SeoWebsitesData();
                            _SeoWebsitesData.domainUrl = reader["DomainUrl"].ToString();
                            _SeoWebsitesData.alexaRank = reader["TrafficRank"].ToString();
                            _SeoWebsitesData.worthPrice = reader["WebsitePrice"].ToString();
                            _SeoWebsitesData.RecentlyAddDate = reader["EntryDateSort"].ToString();
                            _SeoWebsitesData.RecentlyAddDate = reader["EntryDate"].ToString();
                            _SeoWebsitesData.ImageURL = reader["ImageUrl"].ToString();
                            _lstSeoWebsitesData.Add(_SeoWebsitesData);
                        }
                    }
                    return _lstSeoWebsitesData;
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB("", "Show Save data", ex, "MultiTaskProcess GetCompleteSeoInfoByHostName");
                    throw new ApplicationException(ex.ToString());
                }
                finally
                {
                    reader.Dispose();
                    command.Dispose();
                    connection.Dispose();
                }
            });
        }
        public Dictionary<string, string> SiteMapAllHostName()
        {
            var connection = new SqlConnection(asyncConnectionString);
            connection.Open();
            var command = new SqlCommand("GetAllCalculatedHostName", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            SqlDataReader reader = command.ExecuteReader();
            Dictionary<string, string> lstHost = new Dictionary<string, string>();
            try
            {
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        lstHost.Add(Convert.ToString(reader["DomainUrl"]), Convert.ToString(reader["LastModified"]));
                    }
                }
                return lstHost;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.ToString());
            }
            finally
            {
                reader.Dispose();
                command.Dispose();
                connection.Dispose();
            }
        }
        public Task<SeoMain> DomainCompleteInfoByName(string HostName)
        {
            var connection = new SqlConnection(asyncConnectionString);
            connection.Open();
            var command = new SqlCommand("GetWebsiteData", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            SqlParameter i_Page_Index = command.Parameters.Add("@HostName", SqlDbType.NVarChar);
            i_Page_Index.Direction = ParameterDirection.Input;
            i_Page_Index.Value = HostName;
            SeoMain model = new SeoMain();
            Alexa _Alexa = new Alexa();
            GooglePageSpeed _GooglePageSpeed = new GooglePageSpeed();
            PageStats _PageStats = new PageStats();
            MetaTagsData _MetaTagsData = new MetaTagsData();
            WhoisData _WhoisData = new WhoisData();
            ArrayList _ArrayList = new ArrayList();
            LocationData _LocationData = new LocationData();
            //EstimatorUniqueData _EstimatorUniqueData = new EstimatorUniqueData();
            WhoisCustomData _WhoisCustomData = new WhoisCustomData();
            _WhoisCustomData.domainRegistrationDate = "1/1/1900";
            var readerTask = Task<SqlDataReader>.Factory.FromAsync(command.BeginExecuteReader, command.EndExecuteReader, null);
            return readerTask.ContinueWith(t =>
            {
                var reader = t.Result;
                try
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            model.HostName = reader["DomainUrl"].ToString();
                            model.IPAddress = reader["DomainIP"].ToString();

                            model.PingInfo = reader["PingInfo"].ToString().Split(new string[] { "###" }, StringSplitOptions.None).ToList();
                            model.TraceRoute = reader["TraceRoute"].ToString().Split(new string[] { "###" }, StringSplitOptions.None).ToList();
                            model.PortScan = reader["PortScan"].ToString().Split(new string[] { "###" }, StringSplitOptions.None).ToList();

                            model.HeadersAnalysis = reader["HeaderAnalysis"].ToString().Split(new string[] { "###" }, StringSplitOptions.None).ToList();

                            model.BingIndex = reader["BingIndex"].ToString();
                            model.GooglePageRank = Convert.ToInt32(reader["GooglePageRank"].ToString());
                            model.GoogleIndex = reader["GoogleIndex"].ToString();
                            model.WebsiteImage = "~/screenshoot/" + reader["ImageUrl"].ToString();
                            model.WorthPriceImage = "~/WorthImage/" + reader["WorthImageUrl"].ToString();
                            model.SiteAdviceGoogle = reader["GoogleAdvice"].ToString();
                            model.SiteAdviceMcafee = reader["McafeeAdvice"].ToString();
                            model.SiteAdviceMcafeeCategory = reader["McafeeCategory"].ToString();
                            model.SiteAdviceAvg = reader["AvgAdvice"].ToString();
                            model.SiteAdviceNorton = reader["NortonAdvice"].ToString();
                            model.SiteAdviceMyWot = reader["WotAdvice"].ToString();
                            model.LastUpdateDate = reader["LastUpdateDate"].ToString();
                            model.EligibleForUpdate = Convert.ToBoolean(reader["EligibleForUpdate"]);

                            //model.WebsitePrRate = Convert.ToDouble(reader["WebsitePrRate"]);
                            //model.WebsitePrice = Convert.ToDouble(reader["WebsitePrice"]);
                            //model.WebsitePriceShort = reader["WebsitePriceShort"].ToString();

                            model.buffer = Convert.ToInt32(reader["buffer"]);
                            model.facebook = Convert.ToInt32(reader["FacebookLikes"]);
                            model.google = Convert.ToInt32(reader["GPlus"]);
                            model.hackernews = Convert.ToInt32(reader["hackernews"]);
                            model.hatena = Convert.ToInt32(reader["hatena"]);
                            model.linkedin = Convert.ToInt32(reader["LinkedIn"]);
                            model.mailru = Convert.ToInt32(reader["mailru"]);
                            model.odnoklassniki = Convert.ToInt32(reader["odnoklassniki"]);
                            model.pinterest = Convert.ToInt32(reader["PinteRest"]);
                            model.pocket = Convert.ToInt32(reader["pocket"]);
                            model.reddit = Convert.ToInt32(reader["reddit"]);
                            model.scoopit = Convert.ToInt32(reader["scoopit"]);
                            model.stumbleupon = Convert.ToInt32(reader["Stumbleupon"]);
                            model.twitter = Convert.ToInt32(reader["Tweets"]);
                            model.vk = Convert.ToInt32(reader["vk"]);
                            model.weibo = Convert.ToInt32(reader["weibo"]);
                            model.xing = Convert.ToInt32(reader["xing"]);

                            //_EstimatorUniqueData.EstimatedDailyAdsRevenue = Convert.ToDouble(reader["EstimatedDailyAdsRevenue"]);
                            //_EstimatorUniqueData.EstimatedDailyPageViews = Convert.ToDouble(reader["EstimatedDailyPageViews"]);
                            //_EstimatorUniqueData.EstimatedMonthlyAdsRevenue = Convert.ToDouble(reader["EstimatedMonthlyAdsRevenue"]);
                            //_EstimatorUniqueData.EstimatedMonthlyPageViews = Convert.ToDouble(reader["EstimatedMonthlyPageViews"]);
                            //_EstimatorUniqueData.EstimatedUniqueDailyVisitors = Convert.ToDouble(reader["EstimatedUniqueDailyVisitors"]);
                            //_EstimatorUniqueData.EstimatedUniqueMonthlyVisitors = Convert.ToDouble(reader["EstimatedUniqueMonthlyVisitors"]);
                            //_EstimatorUniqueData.EstimatedUniqueYearlyVisitors = Convert.ToDouble(reader["EstimatedUniqueYearlyVisitors"]);
                            //_EstimatorUniqueData.EstimatedYearlyAdsRevenue = Convert.ToDouble(reader["EstimatedYearlyAdsRevenue"]);
                            //_EstimatorUniqueData.EstimatedYearlyPageViews = Convert.ToDouble(reader["EstimatedYearlyPageViews"]);

                            //model.EstimatorUniqueData = _EstimatorUniqueData;


                            _Alexa.ClaimedDate = reader["AlexaClaimedDate"].ToString();
                            _Alexa.LinksIn = Convert.ToInt32(reader["AlexaLinksIn"].ToString());
                            _Alexa.RankDelta = Convert.ToInt32(reader["AlexaRankDelta"].ToString());
                            _Alexa.ReachRank = Convert.ToInt32(reader["AlexaReachRank"].ToString());
                            _Alexa.TrafficRank = Convert.ToInt32(reader["AlexaTrafficRank"].ToString());

                            _GooglePageSpeed.kind = reader["GoogleKind"].ToString();
                            _GooglePageSpeed.responseCode = Convert.ToInt32(reader["GoogleResponseCode"].ToString());
                            _GooglePageSpeed.title = reader["GoogleTitle"].ToString();
                            _GooglePageSpeed.score = Convert.ToInt32(reader["GoogleScore"].ToString());

                            _PageStats.numberResources = Convert.ToInt32(reader["GoogleNumberResources"].ToString());
                            _PageStats.numberHosts = Convert.ToInt32(reader["GoogleNumberHosts"].ToString());
                            _PageStats.totalRequestBytes = Convert.ToInt32(reader["GoogleTotalRequestBytes"].ToString());
                            _PageStats.numberStaticResources = Convert.ToInt32(reader["GoogleNumberStaticResources"].ToString());
                            _PageStats.htmlResponseBytes = Convert.ToInt32(reader["GoogleHtmlResponseBytes"].ToString());
                            _PageStats.cssResponseBytes = Convert.ToInt32(reader["GoogleCssResponseBytes"].ToString());
                            _PageStats.imageResponseBytes = Convert.ToInt32(reader["GoogleImageResponseBytes"].ToString());
                            _PageStats.javascriptResponseBytes = Convert.ToInt32(reader["GoogleJavascriptResponseBytes"].ToString());
                            _PageStats.numberJsResources = Convert.ToInt32(reader["GoogleNumberJsResources"].ToString());
                            _PageStats.numberCssResources = Convert.ToInt32(reader["GoogleNumberCssResources"].ToString());

                            _MetaTagsData.Title = reader["ScrapTitle"].ToString();
                            _MetaTagsData.Keyword = reader["ScrapKeyword"].ToString();
                            _MetaTagsData.Description = reader["ScrapDescription"].ToString();
                            _MetaTagsData.Charset = reader["ScrapCharset"].ToString();
                            _MetaTagsData.ViewPort = reader["ScrapViewPort"].ToString();
                            _MetaTagsData.DublinCore = reader["ScrapDublinCore"].ToString();
                            _MetaTagsData.OgMetaProperties = reader["ScrapOgMetaProperties"].ToString();
                            _MetaTagsData.MetaProperties = reader["ScrapMetaProperties"].ToString();
                            _MetaTagsData.MetaName = reader["ScrapMetaName"].ToString();
                            _MetaTagsData.CompleteHtml = reader["ScrapCompleteHtml"].ToString();
                            _MetaTagsData.TotalH1 = Convert.ToInt32(reader["TotalH1"]);
                            _MetaTagsData.TotalH2 = Convert.ToInt32(reader["TotalH2"]);
                            _MetaTagsData.TotalH3 = Convert.ToInt32(reader["TotalH3"]);
                            _MetaTagsData.TotalH4 = Convert.ToInt32(reader["TotalH4"]);
                            _MetaTagsData.TotalH5 = Convert.ToInt32(reader["TotalH5"]);
                            _MetaTagsData.TotalH6 = Convert.ToInt32(reader["TotalH6"]);
                            _MetaTagsData.TotalImg = Convert.ToInt32(reader["TotalImg"]);
                            _MetaTagsData.TotalIframe = Convert.ToInt32(reader["TotalIframe"]);
                            _MetaTagsData.TotalInternalLinks = Convert.ToInt32(reader["TotalInternalLinks"]);
                            _MetaTagsData.TotalExternalLinks = Convert.ToInt32(reader["TotalExternalLinks"]);
                            _MetaTagsData.TotalNoFollowLinks = Convert.ToInt32(reader["TotalNoFollowLinks"]);
                            _MetaTagsData.GoogleAdsenseId = reader["GoogleAdsenseId"].ToString();
                            _MetaTagsData.GoogleAnalyticsId = reader["GoogleAnalyticsId"].ToString();

                            _WhoisData.Domain = HostName;
                            _WhoisData.Server = reader["WhoisServer"].ToString();
                            _WhoisData.Created = reader["WhoisCreated"].ToString();

                            _LocationData.city = reader["city"].ToString();
                            _LocationData.country_code = reader["country_code"].ToString();
                            _LocationData.country_name = reader["country_name"].ToString();
                            _LocationData.latitude = reader["latitude"].ToString();
                            _LocationData.longitude = reader["longitude"].ToString();
                            _LocationData.region_name = reader["region_name"].ToString();
                            _LocationData.city_url_slug = CommanUtilities.ToUrlSlug(_LocationData.city);
                            _LocationData.region_name_url_slug = CommanUtilities.ToUrlSlug(_LocationData.region_name);
                            _LocationData.country_name_url_slug = CommanUtilities.ToUrlSlug(_LocationData.country_name);
                        }
                        if (reader.NextResult())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    string item = reader["Text"].ToString();
                                    if (item.Contains("Creation Date:"))
                                    {
                                        string input = item.Replace("Creation Date:", "").Trim();
                                        DateTime dateTime;
                                        if (DateTime.TryParse(input, out dateTime))
                                        {
                                            _WhoisCustomData.domainRegistrationDate = dateTime.ToString("dd-MMM-yyyy");
                                        }
                                        else
                                        {
                                            _WhoisCustomData.domainRegistrationDate = item.ToString().Split(':')[1].Trim().ToUpper();

                                            if (_WhoisCustomData.domainRegistrationDate.Contains("OCT"))
                                            {
                                                _WhoisCustomData.domainRegistrationDate = _WhoisCustomData.domainRegistrationDate.Replace("OCT", "$$");
                                                if (_WhoisCustomData.domainRegistrationDate.IndexOf("T") > -1)
                                                {
                                                    _WhoisCustomData.domainRegistrationDate = _WhoisCustomData.domainRegistrationDate.Substring(0, _WhoisCustomData.domainRegistrationDate.IndexOf("T")).Trim();
                                                }
                                                _WhoisCustomData.domainRegistrationDate = _WhoisCustomData.domainRegistrationDate.Replace("$$", "OCT");
                                            }
                                            else
                                            {
                                                if (_WhoisCustomData.domainRegistrationDate.IndexOf("T") > -1)
                                                {
                                                    _WhoisCustomData.domainRegistrationDate = _WhoisCustomData.domainRegistrationDate.Substring(0, _WhoisCustomData.domainRegistrationDate.IndexOf("T")).Trim();
                                                }
                                            }
                                            if (_WhoisCustomData.domainRegistrationDate.EndsWith("00"))
                                            {
                                                _WhoisCustomData.domainRegistrationDate = _WhoisCustomData.domainRegistrationDate.Substring(0, _WhoisCustomData.domainRegistrationDate.Length - 2).Trim();
                                            }
                                            if (_WhoisCustomData.domainRegistrationDate.EndsWith("-"))
                                            {
                                                _WhoisCustomData.domainRegistrationDate = _WhoisCustomData.domainRegistrationDate.Substring(0, _WhoisCustomData.domainRegistrationDate.Length - 1).Trim();
                                            }
                                            if (_WhoisCustomData.domainRegistrationDate.IndexOf(" ") > -1)
                                            {
                                                _WhoisCustomData.domainRegistrationDate = _WhoisCustomData.domainRegistrationDate.Substring(0, _WhoisCustomData.domainRegistrationDate.IndexOf(" ")).Trim();
                                            }
                                        }
                                    }
                                    if (item.Contains("Registrant Name:"))
                                    {
                                        _WhoisCustomData.RegiName = item.Split(':')[1].Trim();
                                    }
                                    if (item.Contains("Registrant Email:"))
                                    {
                                        _WhoisCustomData.RegiEmail = item.Split(':')[1].Trim();
                                    }
                                    if (item.Contains("Registrant Phone:"))
                                    {
                                        _WhoisCustomData.RegiMobile = item.Split(':')[1].Trim();
                                    }
                                    if (item.Contains("Registrant Organization:"))
                                    {
                                        _WhoisCustomData.RegiOrganization = item.Split(':')[1].Trim();
                                    }
                                    if (item.Contains("Registrant Street:") || item.Contains("Registrant Street1:"))
                                    {
                                        _WhoisCustomData.RegiStreet = item.Split(':')[1].Trim();
                                    }
                                    if (item.Contains("Registrant City:"))
                                    {
                                        _WhoisCustomData.RegiCity = item.Split(':')[1].Trim();
                                    }
                                    if (item.Contains("Registrant State/Province:"))
                                    {
                                        _WhoisCustomData.RegiState = item.Split(':')[1].Trim();
                                    }
                                    if (item.Contains("Registrant Postal Code:"))
                                    {
                                        _WhoisCustomData.RegiPostalCode = item.Split(':')[1].Trim();
                                    }
                                    if (item.Contains("Registrant Country:"))
                                    {
                                        _WhoisCustomData.RegiCountry = item.Split(':')[1].Trim();
                                    }
                                    _ArrayList.Add(item);
                                }
                            }
                        }
                        _GooglePageSpeed.pageStats = _PageStats;
                        _WhoisData.Text = _ArrayList;
                        model.alexa = _Alexa;
                        model.GooglePageSpeed = _GooglePageSpeed;
                        model.MetaTags = _MetaTagsData;
                        model.whois = _WhoisData;
                        model.WebsiteHostLocation = _LocationData;


                        double WebsitePrRate = 0.0; double WebsitePrice = 0.0;
                        MultiTaskProcess _MultiTaskProcess = new MultiTaskProcess("", "");
                        _MultiTaskProcess.CalculateWebsiteCost(model.facebook, model.google, model.twitter, Convert.ToInt64(model.GoogleIndex), Convert.ToInt64(model.BingIndex), Convert.ToInt64(model.BingIndex), Convert.ToInt64(model.GooglePageRank), Convert.ToInt64(model.GoogleBackLinks), Convert.ToInt64(model.alexa.TrafficRank), out WebsitePrRate, out WebsitePrice);

                        model.EstimatorUniqueData = _MultiTaskProcess.estimatorUniqueData(Convert.ToInt32(model.alexa.TrafficRank));

                        model.WebsitePrRate = WebsitePrRate;
                        model.WebsitePrice = WebsitePrice + model.EstimatorUniqueData.EstimatedYearlyAdsRevenue;
                        model.WebsitePriceShort = _MultiTaskProcess.getShortPrice(WebsitePrice + model.EstimatorUniqueData.EstimatedYearlyAdsRevenue);

                        if (_WhoisData.Text.Count > 0)
                        {
                            _WhoisCustomData.RegiAddress = string.IsNullOrEmpty(_WhoisCustomData.RegiOrganization) ? "" : _WhoisCustomData.RegiOrganization.Replace(".", "").Replace(",", "") + ", ";
                            _WhoisCustomData.RegiAddress += string.IsNullOrEmpty(_WhoisCustomData.RegiStreet) ? "" : _WhoisCustomData.RegiStreet.Replace(".", "").Replace(",", "") + ", ";
                            _WhoisCustomData.RegiAddress += string.IsNullOrEmpty(_WhoisCustomData.RegiCity) ? "" : _WhoisCustomData.RegiCity.Replace(".", "").Replace(",", "") + ", ";
                            _WhoisCustomData.RegiAddress += string.IsNullOrEmpty(_WhoisCustomData.RegiState) ? "" : _WhoisCustomData.RegiState.Replace(".", "").Replace(",", "") + ", ";
                            _WhoisCustomData.RegiAddress += string.IsNullOrEmpty(_WhoisCustomData.RegiPostalCode) ? "" : _WhoisCustomData.RegiPostalCode.Replace(".", "").Replace(",", "") + ", ";
                            _WhoisCustomData.RegiAddress += string.IsNullOrEmpty(_WhoisCustomData.RegiCountry) ? "" : _WhoisCustomData.RegiCountry.Replace(".", "").Replace(",", "") + ".";
                        }
                        try
                        {
                            _WhoisCustomData.domainAge = new DomainAgeCalculator().calculateAge(Convert.ToDateTime(_WhoisCustomData.domainRegistrationDate));
                        }
                        catch
                        {
                            _WhoisCustomData.domainAge = new domainAge { years = 100, months = 100, days = 100 };
                        }

                        model.WhoisCustomData = _WhoisCustomData;
                        model.MetaDescription = model.HostName + " estimated website worth and domain value is $ ";
                        model.MetaDescription += model.WebsitePrice + ". How much is your website worth? ";
                        model.MetaDescription += Application.Name + " is a free website worth calculator and domain value estimator tool.";
                    }
                    return model;
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(HostName, "Show Save data", ex, "MultiTaskProcess GetCompleteSeoInfoByHostName");
                    throw new ApplicationException(ex.ToString());
                }
                finally
                {
                    reader.Dispose();
                    command.Dispose();
                    connection.Dispose();
                }
            });
        }
        public int SEOMainDataInsert(SeoMain _PriceMatrics)
        {
            var connection = new SqlConnection(asyncConnectionString);
            connection.Open();
            var command = new SqlCommand("SEOMainDataInsert", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add(new SqlParameter("@xmlGooglePageSpeed", CommanUtilities.ObjectToXml(_PriceMatrics.GooglePageSpeed)));
            command.Parameters.Add(new SqlParameter("@IsActive", _PriceMatrics.IsActive));
            command.Parameters.Add(new SqlParameter("@GoogleBackLinks", _PriceMatrics.GoogleBackLinks));
            command.Parameters.Add(new SqlParameter("@PageRank", _PriceMatrics.GooglePageRank));
            command.Parameters.Add(new SqlParameter("@GoogleIndexPage", _PriceMatrics.GoogleIndex));
            command.Parameters.Add(new SqlParameter("@WebsiteImage", _PriceMatrics.WebsiteImage));
            command.Parameters.Add(new SqlParameter("@IsNoImage", _PriceMatrics.IsNoImage));
            command.Parameters.Add(new SqlParameter("@WorthImageUrl", _PriceMatrics.WorthPriceImage));
            command.Parameters.Add(new SqlParameter("@xmlWhoisStats", CommanUtilities.ObjectToXml(_PriceMatrics.whois)));
            command.Parameters.Add(new SqlParameter("@xmlAlexaStats", CommanUtilities.ObjectToXml(_PriceMatrics.alexa)));
            command.Parameters.Add(new SqlParameter("@xmlScrapHtml", CommanUtilities.ObjectToXml(_PriceMatrics.MetaTags)));
            command.Parameters.Add(new SqlParameter("@HostName", _PriceMatrics.HostName));
            command.Parameters.Add(new SqlParameter("@IPAddress", _PriceMatrics.IPAddress));
            command.Parameters.Add(new SqlParameter("@BingIndexPage", _PriceMatrics.BingIndex));
            command.Parameters.Add(new SqlParameter("@Tweets", _PriceMatrics.twitter));
            command.Parameters.Add(new SqlParameter("@Likes", _PriceMatrics.facebook));
            command.Parameters.Add(new SqlParameter("@Stumble", _PriceMatrics.stumbleupon));
            command.Parameters.Add(new SqlParameter("@PlusOnes", _PriceMatrics.google));
            command.Parameters.Add(new SqlParameter("@PinteRest", _PriceMatrics.pinterest));
            command.Parameters.Add(new SqlParameter("@LinkedIn", _PriceMatrics.linkedin));
            command.Parameters.Add(new SqlParameter("@buffer", _PriceMatrics.buffer));
            command.Parameters.Add(new SqlParameter("@hackernews", _PriceMatrics.hackernews));
            command.Parameters.Add(new SqlParameter("@hatena", _PriceMatrics.hatena));
            command.Parameters.Add(new SqlParameter("@mailru", _PriceMatrics.mailru));
            command.Parameters.Add(new SqlParameter("@odnoklassniki", _PriceMatrics.odnoklassniki));
            command.Parameters.Add(new SqlParameter("@pocket", _PriceMatrics.pocket));
            command.Parameters.Add(new SqlParameter("@reddit", _PriceMatrics.reddit));
            command.Parameters.Add(new SqlParameter("@scoopit", _PriceMatrics.scoopit));
            command.Parameters.Add(new SqlParameter("@vk", _PriceMatrics.vk));
            command.Parameters.Add(new SqlParameter("@weibo", _PriceMatrics.weibo));
            command.Parameters.Add(new SqlParameter("@xing", _PriceMatrics.xing));
            command.Parameters.Add(new SqlParameter("@SiteAdviceGoogle", _PriceMatrics.SiteAdviceGoogle));
            command.Parameters.Add(new SqlParameter("@SiteAdviceMcafee", _PriceMatrics.SiteAdviceMcafee));
            command.Parameters.Add(new SqlParameter("@SiteAdviceMcafeeCategory", _PriceMatrics.SiteAdviceMcafeeCategory));
            command.Parameters.Add(new SqlParameter("@SiteAdviceMyWot", _PriceMatrics.SiteAdviceMyWot));
            command.Parameters.Add(new SqlParameter("@SiteAdviceAvg", _PriceMatrics.SiteAdviceAvg));
            command.Parameters.Add(new SqlParameter("@SiteAdviceNorton", _PriceMatrics.SiteAdviceNorton));
            command.Parameters.Add(new SqlParameter("@WebsiteHostLocation", CommanUtilities.ObjectToXml(_PriceMatrics.WebsiteHostLocation)));
            command.Parameters.Add(new SqlParameter("@WebsitePrRate", _PriceMatrics.WebsitePrRate));
            command.Parameters.Add(new SqlParameter("@WebsitePrice", _PriceMatrics.WebsitePrice));
            command.Parameters.Add(new SqlParameter("@WebsitePriceShort", _PriceMatrics.WebsitePriceShort));
            command.Parameters.Add(new SqlParameter("@EstimatedUniqueDailyVisitors", _PriceMatrics.EstimatorUniqueData.EstimatedUniqueDailyVisitors));
            command.Parameters.Add(new SqlParameter("@EstimatedUniqueMonthlyVisitors", _PriceMatrics.EstimatorUniqueData.EstimatedUniqueMonthlyVisitors));
            command.Parameters.Add(new SqlParameter("@EstimatedUniqueYearlyVisitors", _PriceMatrics.EstimatorUniqueData.EstimatedUniqueYearlyVisitors));
            command.Parameters.Add(new SqlParameter("@EstimatedDailyAdsRevenue", _PriceMatrics.EstimatorUniqueData.EstimatedDailyAdsRevenue));
            command.Parameters.Add(new SqlParameter("@EstimatedMonthlyAdsRevenue", _PriceMatrics.EstimatorUniqueData.EstimatedMonthlyAdsRevenue));
            command.Parameters.Add(new SqlParameter("@EstimatedYearlyAdsRevenue", _PriceMatrics.EstimatorUniqueData.EstimatedYearlyAdsRevenue));
            command.Parameters.Add(new SqlParameter("@EstimatedDailyPageViews", _PriceMatrics.EstimatorUniqueData.EstimatedDailyPageViews));
            command.Parameters.Add(new SqlParameter("@EstimatedMonthlyPageViews", _PriceMatrics.EstimatorUniqueData.EstimatedMonthlyPageViews));
            command.Parameters.Add(new SqlParameter("@EstimatedYearlyPageViews", _PriceMatrics.EstimatorUniqueData.EstimatedYearlyPageViews));
            command.Parameters.Add(new SqlParameter("@PortScan", _PriceMatrics.PortScan != null ? String.Join("###", _PriceMatrics.PortScan.ToArray()) : string.Empty));
            command.Parameters.Add(new SqlParameter("@TraceRoute", _PriceMatrics.TraceRoute != null ? String.Join("###", _PriceMatrics.TraceRoute.ToArray()) : string.Empty));
            command.Parameters.Add(new SqlParameter("@PingInfo", _PriceMatrics.PingInfo != null ? String.Join("###", _PriceMatrics.PingInfo.ToArray()) : string.Empty));
            command.Parameters.Add(new SqlParameter("@HeaderAnalysis", _PriceMatrics.HeadersAnalysis != null ? String.Join("###", _PriceMatrics.HeadersAnalysis.ToArray()) : string.Empty));
            var PortScan = CommanUtilities.ObjectToXml(_PriceMatrics.PortScan);
            var TraceRoute = CommanUtilities.ObjectToXml(_PriceMatrics.TraceRoute);
            var PingInfo = CommanUtilities.ObjectToXml(_PriceMatrics.PingInfo);
            var HeadersAnalysis = CommanUtilities.ObjectToXml(_PriceMatrics.HeadersAnalysis);
            IAsyncResult result = command.BeginExecuteNonQuery();
            return command.EndExecuteNonQuery(result);
        }
        public void InsertExceptionInToDB(string IP_Address, string Exep_Url, Exception exdb, string errorLocation)
        {
            string Location = CommanUtilities.GetVisitor(IP_Address);
            var connection = new SqlConnection(asyncConnectionString);
            connection.Open();
            var command = new SqlCommand("ExceptionLoggingToDataBase", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add(new SqlParameter("@ExceptionFunctionName", errorLocation));
            command.Parameters.Add(new SqlParameter("@ExceptionMsg", exdb.Message.ToString()));
            command.Parameters.Add(new SqlParameter("@ExceptionType", exdb.GetType().Name.ToString()));
            command.Parameters.Add(new SqlParameter("@ExceptionURL", Exep_Url));
            command.Parameters.Add(new SqlParameter("@ExceptionSource", exdb.StackTrace.ToString()));
            command.Parameters.Add(new SqlParameter("@ExceptionIP", IP_Address));
            command.Parameters.Add(new SqlParameter("@ExceptionLocation", Location));
            IAsyncResult result = command.BeginExecuteNonQuery();
            command.EndExecuteNonQuery(result);
        }
        public void InsertInToDBTest(string IP_Address, string Exep_Url, string errorLocation)
        {
            string Location = CommanUtilities.GetVisitor(IP_Address);
            var connection = new SqlConnection(asyncConnectionString);
            connection.Open();
            var command = new SqlCommand("ExceptionLoggingToDataBase", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add(new SqlParameter("@ExceptionFunctionName", errorLocation));
            command.Parameters.Add(new SqlParameter("@ExceptionMsg", null));
            command.Parameters.Add(new SqlParameter("@ExceptionType", null));
            command.Parameters.Add(new SqlParameter("@ExceptionURL", Exep_Url));
            command.Parameters.Add(new SqlParameter("@ExceptionSource", null));
            command.Parameters.Add(new SqlParameter("@ExceptionIP", IP_Address));
            command.Parameters.Add(new SqlParameter("@ExceptionLocation", Location));
            IAsyncResult result = command.BeginExecuteNonQuery();
            command.EndExecuteNonQuery(result);
        }
        public Task<MetaTagdetails> SeoMetadetail(string PageName, string FieldName, string FieldId)
        {
            var connection = new SqlConnection(asyncConnectionString);
            connection.Open();
            var command = new SqlCommand("SeoMetadetail", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            SqlParameter i_Page_Index = command.Parameters.Add("@PageName", SqlDbType.NVarChar);
            i_Page_Index.Direction = ParameterDirection.Input;
            i_Page_Index.Value = PageName;
            SqlParameter i_FieldName = command.Parameters.Add("@FieldName", SqlDbType.NVarChar);
            i_FieldName.Direction = ParameterDirection.Input;
            i_FieldName.Value = FieldName;
            SqlParameter i_FieldId = command.Parameters.Add("@FieldId", SqlDbType.NVarChar);
            i_FieldId.Direction = ParameterDirection.Input;
            i_FieldId.Value = FieldId;
            MetaTagdetails _MetaTagdetails = new MetaTagdetails();
            var readerTask = Task<SqlDataReader>.Factory.FromAsync(command.BeginExecuteReader, command.EndExecuteReader, null);
            return readerTask.ContinueWith(t =>
            {
                var reader = t.Result;
                try
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            _MetaTagdetails.title = reader["Title"].ToString();
                            _MetaTagdetails.decs = reader["Description"].ToString();
                            _MetaTagdetails.mainDivContent = reader["MainDivContent"].ToString();
                            _MetaTagdetails.footerDivContent = reader["FooterDivContent"].ToString();
                        }
                    }
                    return _MetaTagdetails;
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB("SeoMetadetail", "Show Save data", ex, "SeoMetadetail");
                    throw new ApplicationException(ex.ToString());
                }
                finally
                {
                    reader.Dispose();
                    command.Dispose();
                    connection.Dispose();
                }
            });
        }
        public void InsertImageToolName(string domain, string ToolName)
        {
            var connection = new SqlConnection(asyncConnectionString);
            connection.Open();
            var command = new SqlCommand("InsertImageGenerateToolName", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add(new SqlParameter("@Domain_Name", domain));
            command.Parameters.Add(new SqlParameter("@ToolName", ToolName));
            IAsyncResult result = command.BeginExecuteNonQuery();
            command.EndExecuteNonQuery(result);
        }
        public void DomainTracking(string domain, string RestrictionText, int tag)
        {
            var connection = new SqlConnection(asyncConnectionString);
            connection.Open();
            var command = new SqlCommand("InsertDomainTracking", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add(new SqlParameter("@domain", domain));
            command.Parameters.Add(new SqlParameter("@tag", tag));
            command.Parameters.Add(new SqlParameter("@RestrictionText", RestrictionText));
            IAsyncResult result = command.BeginExecuteNonQuery();
            command.EndExecuteNonQuery(result);
        }
        public Task<List<string>> IsCheckBadKeywordHave(string html)
        {
            var connection = new SqlConnection(asyncConnectionString);
            connection.Open();
            var command = new SqlCommand("IsCheckBadKeywordHave", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            SqlParameter i_title = command.Parameters.Add("@html", SqlDbType.NVarChar);
            i_title.Direction = ParameterDirection.Input;
            i_title.Value = html;

            List<string> result = new List<string>();
            var readerTask = Task<SqlDataReader>.Factory.FromAsync(command.BeginExecuteReader, command.EndExecuteReader, null);
            return readerTask.ContinueWith(t =>
            {
                var reader = t.Result;
                try
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            result.Add(reader["result"].ToString());
                        }
                    }
                    return result;
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB("", "Show Save data", ex, "MultiTaskProcess IsCheckBadKeywordHave");
                    throw new ApplicationException(ex.ToString());
                }
                finally
                {
                    reader.Dispose();
                    command.Dispose();
                    connection.Dispose();
                }
            });
        }
        public void SaveProcess(int ProcessID, string ProcessName, string DomainName)
        {
            var connection = new SqlConnection(asyncConnectionString);
            connection.Open();
            var command = new SqlCommand("SaveProcessID", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add(new SqlParameter("@ProcessID", ProcessID));
            command.Parameters.Add(new SqlParameter("@ProcessName", ProcessName));
            command.Parameters.Add(new SqlParameter("@doaminName", DomainName));
            IAsyncResult result = command.BeginExecuteNonQuery();
            command.EndExecuteNonQuery(result);
        }
        public BlockService BlockServiceGetByClientIP(string ClientIPAddress)
        {
            var connection = new SqlConnection(asyncConnectionString);
            connection.Open();
            var command = new SqlCommand("BlockServiceGetByClientIP", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            SqlParameter i_ClientIPAddress = command.Parameters.Add("@ClientIPAddress", SqlDbType.NVarChar);
            i_ClientIPAddress.Direction = ParameterDirection.Input;
            i_ClientIPAddress.Value = ClientIPAddress;
            SqlDataReader reader = command.ExecuteReader();
            BlockService model = new BlockService();
            try
            {
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        model.IsAllowGoogleAdsence = Convert.ToBoolean(reader["IsAllowGoogleAdsence"]);
                        model.IsAllowGoogleAnalytics = Convert.ToBoolean(reader["IsAllowGoogleAnalytics"]);
                        model.IsAllowMediaAdsence = Convert.ToBoolean(reader["IsAllowMediaAdsence"]);
                        model.IsAllowOtherAllService = Convert.ToBoolean(reader["IsAllowOtherAllService"]);
                    }
                }
                return model;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.ToString());
            }
            finally
            {
                reader.Dispose();
                command.Dispose();
                connection.Dispose();
            }
        }
        public void SaveContactInfo(Contact model)
        {
            string Location = CommanUtilities.GetVisitor(model.IPAddress);
            var connection = new SqlConnection(asyncConnectionString);
            connection.Open();
            var command = new SqlCommand("SaveContactDetails", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add(new SqlParameter("@name", model.name));
            command.Parameters.Add(new SqlParameter("@emailAddress", model.email));
            command.Parameters.Add(new SqlParameter("@message", model.message));
            command.Parameters.Add(new SqlParameter("@subject", model.subject));
            command.Parameters.Add(new SqlParameter("@ipaddress", model.IPAddress));
            command.Parameters.Add(new SqlParameter("@location", Location));
            IAsyncResult result = command.BeginExecuteNonQuery();
            command.EndExecuteNonQuery(result);
        }
        public void SaveNewsletter(Newsletter model)
        {
            string Location = CommanUtilities.GetVisitor(model.IPAddress);
            var connection = new SqlConnection(asyncConnectionString);
            connection.Open();
            var command = new SqlCommand("SaveNewsletter", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add(new SqlParameter("@newsletter_email", model.newsletter_email));
            command.Parameters.Add(new SqlParameter("@ipaddress", model.IPAddress));
            command.Parameters.Add(new SqlParameter("@location", Location));
            IAsyncResult result = command.BeginExecuteNonQuery();
            command.EndExecuteNonQuery(result);
        }
    }
}