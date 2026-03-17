using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace mrsiteprice.UtillityLibrary
{
    public class WebsiteCostCalculator
    {
        private Int64 alexaTotal = 35000001; private Int64 fbLike = 0; private Int64 gPlus = 0; private Int64 tweet = 0; private Int64 googlePage = 0; private Int64 bingPage = 0;
        private Int64 yahooPage = 0; private Int64 pageRank = 0; private Int64 alexa = 0; private Int64 backLinks = 0;

        Dictionary<Object, Object> pageRates = new Dictionary<Object, Object> 
        {
            { "google", 0.15 },{ "bing", 0.10 },{ "yahoo", 0.08 }
        };

        Dictionary<Object, Object> socialRates = new Dictionary<Object, Object> 
        {
            { "google", 0.15 },{ "twitter", 0.08 },{ "facebook", 0.12 }
        };

        Dictionary<Object, Object> prRates = new Dictionary<Object, Object> 
        {
            { 0, 0.5 },{ 1, 0.7 },{ 2, 1 },{ 3, 1.05 },{ 4, 1.15 },{ 5, 1.3 },{ 6, 3.0 },{ 7, 9 },{ 8, 10 },{ 9, 10.5 },{ 10, 11 }
        };

        Dictionary<Object, Object> bonusBasedOnAlexa = new Dictionary<Object, Object> 
        {
            {5 , new Dictionary<Object, Object>{{ "alexa",1.35},{ "backlinks",1},{ "googlepagerank",10}}},
            {10 , new Dictionary<Object, Object>{{ "alexa",1.30},{ "backlinks",1},{ "googlepagerank",9}}},
		    {50 , new Dictionary<Object, Object>{{ "alexa",1.26},{ "backlinks",0.95},{ "googlepagerank",8}}},
		    {100 , new Dictionary<Object, Object>{{ "alexa", 1.25},{ "backlinks",0.90},{ "googlepagerank",7}}},
		    {500 , new Dictionary<Object, Object>{{ "alexa", 1.23},{ "backlinks",0.85},{ "googlepagerank",6}}},
		    {1000 , new Dictionary<Object, Object>{{ "alexa", 1.21},{ "backlinks",0.80},{ "googlepagerank",5}}},
		    {10000 , new Dictionary<Object, Object>{{ "alexa", 1.20},{ "backlinks",0.75},{ "googlepagerank",3}}},
		    {50000 , new Dictionary<Object, Object>{{ "alexa", 1.19},{ "backlinks",0.70},{ "googlepagerank",2}}},
		    {100000 , new Dictionary<Object, Object>{{ "alexa", 1.18},{ "backlinks",0.65},{ "googlepagerank",1}}},
		    {200000 , new Dictionary<Object, Object>{{ "alexa", 1.17},{ "backlinks",0.60},{ "googlepagerank",.1}}},
		    {350000 , new Dictionary<Object, Object>{{ "alexa", 1.16},{ "backlinks",0.55},{ "googlepagerank",.5}}},
		    {400000 , new Dictionary<Object, Object>{{ "alexa", 1.15},{ "backlinks",0.50},{ "googlepagerank",.1}}},
		    {600000 , new Dictionary<Object, Object>{{ "alexa", 1.14},{ "backlinks",0.45},{ "googlepagerank",0}}},
		    {900000 , new Dictionary<Object, Object>{{ "alexa", 1.13},{ "backlinks",0.40},{ "googlepagerank",0}}},
		    {1200000 , new Dictionary<Object, Object>{{ "alexa", 1.12},{ "backlinks",0.30},{ "googlepagerank",0}}},
		    {3000000 , new Dictionary<Object, Object>{{ "alexa", 1.11},{ "backlinks",0.25},{ "googlepagerank",0}}},
		    {5000000 , new Dictionary<Object, Object>{{ "alexa", 1.09},{ "backlinks",0.15},{ "googlepagerank",0}}},
		    {10000000 , new Dictionary<Object, Object>{{ "alexa", 1.07},{ "backlinks",0.05},{ "googlepagerank",0}}},
		    {15000000 , new Dictionary<Object, Object>{{ "alexa", 1.05},{ "backlinks",0.03},{ "googlepagerank",0}}}
        };

        private Int64 abs(Int64 n, Int64 d = 0)
        {
            return (n < 0 ? d : n);
        }

        public void setFbLike(Int64 n)
        {
            fbLike = abs(n);
        }

        public void setGPlus(Int64 n)
        {
            gPlus = abs(n);
        }

        public void setTweet(Int64 n)
        {
            tweet = abs(n);
        }

        public void setGooglePage(Int64 n)
        {
            googlePage = abs(n);
        }

        public void setBingPage(Int64 n)
        {
            bingPage = abs(n);
        }

        public void setYahooPage(Int64 n)
        {
            yahooPage = abs(n);
        }

        public void setPageRank(Int64 n)
        {
            pageRank = abs(n);
        }

        public void setBackLinks(Int64 n)
        {
            backLinks = abs(n);
        }

        public void setAlexa(Int64 n)
        {
            alexa = abs(n);
        }

        public double getPrRate()
        {
            return !string.IsNullOrEmpty(getBonusBasedOnAlexa("googlepagerank")["googlepagerank"].ToString()) ? Convert.ToDouble(getBonusBasedOnAlexa("googlepagerank")["googlepagerank"].ToString()) : 0.1;  // !string.IsNullOrEmpty(prRates[pageRank].ToString()) ? Convert.ToDouble(prRates[pageRank].ToString()) : 0.1;
        }

        private double getAlexaBonus()
        {
            if (alexa <= 0)
            {
                return 0;
            }
            var bonus = getBonusBasedOnAlexa("alexa");
            var diff = alexaTotal - alexa;
            if (diff < 0)
            {
                diff = 0;
            }
            return (1.0 / alexa) * Math.Pow(diff, Convert.ToDouble(bonus["alexa"]));
        }

        private double getSearchEngineBonus()
        {
            var prRate = getPrRate();
            var bonus = (Convert.ToDouble(pageRates["google"]) * prRate * googlePage) + (Convert.ToDouble(pageRates["bing"]) * prRate * bingPage) + (Convert.ToDouble(pageRates["yahoo"]) * prRate * yahooPage);
            return bonus;
        }

        private double getSocialBonus()
        {
            var bonus = (Convert.ToDouble(socialRates["facebook"]) * fbLike) + (Convert.ToDouble(socialRates["twitter"]) * tweet) + (Convert.ToDouble(socialRates["google"]) * gPlus);
            return bonus;
        }

        private double getBackLinksBonus()
        {
            var bonus = getBonusBasedOnAlexa("backlinks");
            return backLinks * Convert.ToDouble(bonus["backlinks"]);
        }

        public double getPrice()
        {
            var socialBonus = getSocialBonus();
            var searchBonus = getSearchEngineBonus();
            var alexaBonus = getAlexaBonus();
            var backLinksBonus = getBackLinksBonus();
            var price = socialBonus + searchBonus + alexaBonus + backLinksBonus;
            return price;
        }

        public void flush()
        {
            fbLike = gPlus = tweet = googlePage = bingPage = yahooPage = pageRank = alexa = backLinks = 0;
        }

        private Dictionary<Object, Object> getBonusBasedOnAlexa(string type)
        {
            double id = 0.1;
            if (type == "alexa")
            {
                id = 0.1;
            }
            else if (type == "backlinks")
            {
                id = 0;
            }
            else
            {
                id = 0;
            }
            if (alexa <= 0)
            {
                var last = Slice(bonusBasedOnAlexa, -1, 1);
                //var last = bonusBasedOnAlexa;

                foreach (var item in bonusBasedOnAlexa)
                {
                    Dictionary<Object, Object> dict = item.Value as Dictionary<Object, Object>;
                    if (type == "alexa")
                    {
                        id = Convert.ToDouble(dict.Values.ElementAt(0));
                        return new Dictionary<Object, Object> { { type, id } };
                    }
                    else if (type == "backlinks")
                    {
                        id = Convert.ToDouble(dict.Values.ElementAt(1));
                        return new Dictionary<Object, Object> { { type, id } };
                    }
                    else
                    {
                        id = Convert.ToDouble(dict.Values.ElementAt(2));
                        return new Dictionary<Object, Object> { { type, id } };
                    }
                }
            }
            foreach (var item in bonusBasedOnAlexa)
            {
                Dictionary<Object, Object> dict = item.Value as Dictionary<Object, Object>;
                if (type == "alexa")
                {
                    id = Convert.ToDouble(dict.Values.ElementAt(0));
                }
                else if (type == "backlinks")
                {
                    id = Convert.ToDouble(dict.Values.ElementAt(1));
                }
                else
                {
                    id = Convert.ToDouble(dict.Values.ElementAt(2));
                }
                if (alexa < Convert.ToInt32(item.Key))
                {
                    break;
                }
            }
            return new Dictionary<Object, Object> { { type, id } };
        }

        Dictionary<Object, Object> Slice(Dictionary<Object, Object> source, int start, int end)
        {
            if (start < 0)
            {
                start = 1;
            }
            if (end < 0) 
            {
                end = source.Count + end;
            }
            int len = end - start;      

            Dictionary<Object, Object> return_source =new Dictionary<object,object>();
            for(int i = start -1 ; i < len; i++ )
            {
                return_source.Add(source.Keys.ElementAt(i),source.Values.ElementAt(i));
            }
            return return_source; 
        }
    }
}

