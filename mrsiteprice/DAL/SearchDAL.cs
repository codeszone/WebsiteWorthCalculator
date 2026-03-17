using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Configuration;
using mrsiteprice.Model;
using mrsiteprice.UtillityLibrary;
using System.Collections;

namespace mrsiteprice.DataAccess
{
    public class SearchDAL
    {
        public static void SEOMainDataInsert(SeoMain _SeoMain)
        {
            SqlConnection myConnection = new SqlConnection();
            string strConnectionString = ConfigurationManager.ConnectionStrings["mrsiteprice"].ConnectionString;
            myConnection.ConnectionString = strConnectionString;
            SqlCommand myCommand = (SqlCommand)myConnection.CreateCommand();
            try
            {
                myCommand.CommandText = "SEOMainDataInsert";
                myCommand.CommandType = CommandType.StoredProcedure;
                myConnection.Open();
                
                //Google Data
                myCommand.Parameters.Add(new SqlParameter("@xmlGooglePageSpeed", CommanUtilities.ObjectToXml(_SeoMain.GooglePageSpeed)));
                myCommand.Parameters.Add(new SqlParameter("@GoogleBackLinks", _SeoMain.GoogleBackLinks));
                myCommand.Parameters.Add(new SqlParameter("@PageRank", _SeoMain.GooglePageRank));
                myCommand.Parameters.Add(new SqlParameter("@GoogleIndexPage", _SeoMain.GoogleIndex));

                myCommand.Parameters.Add(new SqlParameter("@WebsiteImage", _SeoMain.WebsiteImage));

                //Whois Data
                myCommand.Parameters.Add(new SqlParameter("@xmlWhoisStats", CommanUtilities.ObjectToXml(_SeoMain.whois)));
                
                //Alexa Data
                myCommand.Parameters.Add(new SqlParameter("@xmlAlexaStats", CommanUtilities.ObjectToXml(_SeoMain.alexa)));
                
                //Website Data
                myCommand.Parameters.Add(new SqlParameter("@xmlScrapHtml", CommanUtilities.ObjectToXml(_SeoMain.MetaTags)));
                myCommand.Parameters.Add(new SqlParameter("@HostName", _SeoMain.HostName));
                myCommand.Parameters.Add(new SqlParameter("@IPAddress", _SeoMain.IPAddress));

                //Bing Data
                myCommand.Parameters.Add(new SqlParameter("@BingIndexPage", _SeoMain.BingIndex));
                                
                //Social States Data
                myCommand.Parameters.Add(new SqlParameter("@Tweets", _SeoMain.twitter));
                myCommand.Parameters.Add(new SqlParameter("@Likes", _SeoMain.facebook));
                myCommand.Parameters.Add(new SqlParameter("@Stumble", _SeoMain.stumbleupon));
                myCommand.Parameters.Add(new SqlParameter("@PlusOnes", _SeoMain.google));
                myCommand.Parameters.Add(new SqlParameter("@PinteRest", _SeoMain.pinterest));
                myCommand.Parameters.Add(new SqlParameter("@LinkedIn", _SeoMain.linkedin));

                //Site Advice Data
                myCommand.Parameters.Add(new SqlParameter("@SiteAdviceGoogle", _SeoMain.SiteAdviceGoogle));
                myCommand.Parameters.Add(new SqlParameter("@SiteAdviceMcafee", _SeoMain.SiteAdviceMcafee));
                myCommand.Parameters.Add(new SqlParameter("@SiteAdviceAvg", _SeoMain.SiteAdviceAvg));
                myCommand.Parameters.Add(new SqlParameter("@SiteAdviceNorton", _SeoMain.SiteAdviceNorton));

                //Website Location Data
                myCommand.Parameters.Add(new SqlParameter("@WebsiteHostLocation", CommanUtilities.ObjectToXml(_SeoMain.WebsiteHostLocation)));

                //IAsyncResult cres = myCommand.BeginExecuteNonQuery(null, null);
                //int RowsAffected = myCommand.EndExecuteNonQuery(cres);
                int RowsAffected = myCommand.ExecuteNonQuery();
            }
            catch 
            {

            }
            finally
            {
                myConnection.Close();
            }
        }

        public static SeoMain GetWebsiteData(string HostName)
        {
            SqlConnection _con = new SqlConnection(ConfigurationManager.ConnectionStrings["mrsiteprice"].ConnectionString);
            try
            {
                if (_con.State != System.Data.ConnectionState.Open)
                    _con.Open();
                SqlCommand _cmd = _con.CreateCommand();
                _cmd.CommandText = "GetWebsiteData";
                _cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter i_Page_Index = _cmd.Parameters.Add("@HostName", SqlDbType.NVarChar);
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
                
                using (SqlDataReader _reader = _cmd.ExecuteReader())
                {
                    while (_reader.Read())
                    {
                        model.HostName = _reader["DomainUrl"].ToString();
                        model.IPAddress = _reader["DomainIP"].ToString();
                        model.BingIndex = _reader["BingIndex"].ToString();
                        model.GooglePageRank = Convert.ToInt32(_reader["GooglePageRank"].ToString());
                        model.GoogleIndex = _reader["GoogleIndex"].ToString();
                        model.WebsiteImage = "~/screenshoot/" + _reader["ImageUrl"].ToString();
                        model.SiteAdviceGoogle = _reader["GoogleAdvice"].ToString();
                        model.SiteAdviceMcafee = _reader["McafeeAdvice"].ToString();
                        model.SiteAdviceAvg = _reader["AvgAdvice"].ToString();
                        model.SiteAdviceNorton = _reader["NortonAdvice"].ToString();
                        model.LastUpdateDate = _reader["LastUpdateDate"].ToString();

                        _Alexa.ClaimedDate = _reader["AlexaClaimedDate"].ToString();
                        _Alexa.LinksIn = Convert.ToInt32(_reader["AlexaLinksIn"].ToString());
                        _Alexa.RankDelta = Convert.ToInt32(_reader["AlexaRankDelta"].ToString());
                        _Alexa.ReachRank = Convert.ToInt32(_reader["AlexaReachRank"].ToString());
                        _Alexa.TrafficRank = Convert.ToInt32(_reader["AlexaTrafficRank"].ToString());


                        _GooglePageSpeed.kind = _reader["GoogleKind"].ToString();
                        _GooglePageSpeed.responseCode = Convert.ToInt32(_reader["GoogleResponseCode"].ToString());
                        _GooglePageSpeed.title = _reader["GoogleTitle"].ToString();
                        _GooglePageSpeed.score = Convert.ToInt32(_reader["GoogleScore"].ToString());

                        _PageStats.numberResources = Convert.ToInt32(_reader["GoogleNumberResources"].ToString());
                        _PageStats.numberHosts = Convert.ToInt32(_reader["GoogleNumberHosts"].ToString());
                        _PageStats.totalRequestBytes = Convert.ToInt32(_reader["GoogleTotalRequestBytes"].ToString());
                        _PageStats.numberStaticResources = Convert.ToInt32(_reader["GoogleNumberStaticResources"].ToString());
                        _PageStats.htmlResponseBytes = Convert.ToInt32(_reader["GoogleHtmlResponseBytes"].ToString());
                        _PageStats.cssResponseBytes = Convert.ToInt32(_reader["GoogleCssResponseBytes"].ToString());
                        _PageStats.imageResponseBytes = Convert.ToInt32(_reader["GoogleImageResponseBytes"].ToString());
                        _PageStats.javascriptResponseBytes = Convert.ToInt32(_reader["GoogleJavascriptResponseBytes"].ToString());
                        _PageStats.numberJsResources = Convert.ToInt32(_reader["GoogleNumberJsResources"].ToString());
                        _PageStats.numberCssResources = Convert.ToInt32(_reader["GoogleNumberCssResources"].ToString());

                        _MetaTagsData.Title = _reader["ScrapTitle"].ToString();
                        _MetaTagsData.Keyword = _reader["ScrapKeyword"].ToString();
                        _MetaTagsData.Description = _reader["ScrapDescription"].ToString();
                        _MetaTagsData.Charset = _reader["ScrapCharset"].ToString();
                        _MetaTagsData.ViewPort = _reader["ScrapViewPort"].ToString();
                        _MetaTagsData.DublinCore = _reader["ScrapDublinCore"].ToString();
                        _MetaTagsData.OgMetaProperties = _reader["ScrapOgMetaProperties"].ToString();
                        _MetaTagsData.MetaProperties = _reader["ScrapMetaProperties"].ToString();
                        _MetaTagsData.MetaName = _reader["ScrapMetaName"].ToString();
                        _MetaTagsData.CompleteHtml = _reader["ScrapCompleteHtml"].ToString();

                        _WhoisData.Domain = HostName;
                        _WhoisData.Server = _reader["WhoisServer"].ToString();
                        _WhoisData.Created = _reader["WhoisCreated"].ToString();

                        _LocationData.city = _reader["city"].ToString();
                        _LocationData.country_code = _reader["country_code"].ToString();
                        _LocationData.country_name = _reader["country_name"].ToString();
                        _LocationData.latitude = _reader["latitude"].ToString();
                        _LocationData.longitude = _reader["longitude"].ToString();
                        _LocationData.region_name = _reader["region_name"].ToString();
                    }
                    if (_reader.NextResult())
                    {
                        while (_reader.Read())
                        {
                            _ArrayList.Add(_reader["Text"].ToString());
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
                return model;
            }
            catch
            {
                throw;
            }
            finally
            {
                if (_con.State != System.Data.ConnectionState.Closed)
                    _con.Close();
            }
        }

        public static bool CheckWebsiteIsExit(string HostName)
        {
            SqlConnection _con = new SqlConnection(ConfigurationManager.ConnectionStrings["mrsiteprice"].ConnectionString);
            try
            {
                if (_con.State != System.Data.ConnectionState.Open)
                    _con.Open();
                SqlCommand _cmd = _con.CreateCommand();
                _cmd.CommandText = "CheckWebsiteIsExit";
                _cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter i_Page_Index = _cmd.Parameters.Add("@HostName", SqlDbType.NVarChar);
                i_Page_Index.Direction = ParameterDirection.Input;
                i_Page_Index.Value = HostName;
                bool result = false;
                using (SqlDataReader _reader = _cmd.ExecuteReader())
                {
                    while (_reader.Read())
                    {
                        result = true;
                    }                    
                }
                return result;
            }
            catch
            {
                return true;
            }
            finally
            {
                if (_con.State != System.Data.ConnectionState.Closed)
                    _con.Close();
            }
        }
    }
}