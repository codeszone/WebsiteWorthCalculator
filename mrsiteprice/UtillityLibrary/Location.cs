using HtmlAgilityPack;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;

namespace mrsiteprice.UtillityLibrary
{
    public class Location
    {
        private string locApi = "http://freegeoip.net/json/{0}";
        public LocationData get(string ip)
        {
            string jsonString = new System.Net.WebClient().DownloadString(String.Format(locApi, ip));
            dynamic json = JsonConvert.DeserializeObject(jsonString);
            LocationData _LocationData = new LocationData();
            _LocationData.city = !string.IsNullOrEmpty(Convert.ToString(json.city)) ? Convert.ToString(json.city) : "Unknown";
            _LocationData.region_name = !string.IsNullOrEmpty(Convert.ToString(json.region_name)) ? Convert.ToString(json.region_name) : "Unknown" ;
            _LocationData.longitude = !string.IsNullOrEmpty(Convert.ToString(json.longitude)) ? Convert.ToString(json.longitude) : "0";
            _LocationData.country_name = !string.IsNullOrEmpty(Convert.ToString(json.country_name)) ? Convert.ToString(json.country_name) : "Unknown";
            _LocationData.country_code = !string.IsNullOrEmpty(Convert.ToString(json.country_code)) && Convert.ToString(json.country_code).Length != 2 ? Convert.ToString(json.country_code) : "XX";
            _LocationData.latitude = !string.IsNullOrEmpty(Convert.ToString(json.latitude)) ? Convert.ToString(json.latitude) : "Unknown";
            _LocationData.city_url_slug = CommanUtilities.ToUrlSlug(_LocationData.city);
            _LocationData.region_name_url_slug = CommanUtilities.ToUrlSlug(_LocationData.region_name);
            _LocationData.country_name_url_slug = CommanUtilities.ToUrlSlug(_LocationData.country_name);
            return _LocationData;
        }
    }

    public class LocationData
    {
        public string city { get; set; }
        public string city_url_slug { get; set; }
        public string region_name { get; set; }
        public string region_name_url_slug { get; set; }
        public string longitude { get; set; }
        public string latitude { get; set; }
        public string country_name { get; set; }
        public string country_name_url_slug { get; set; }
        public string country_code { get; set; }
    }
}