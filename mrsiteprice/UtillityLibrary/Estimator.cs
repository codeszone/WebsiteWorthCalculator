using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace mrsiteprice.UtillityLibrary
{
    public class Estimator
    {
        private Int64 alexa = 0;
        const double AVERAGE_DAYS_IN_MONTH = 29.53;
        const double POWER = -0.732;
        const Int64 MAX_UNIQUE_VISITORS_PER_DAY = 7000000;
        const Int64 ESTIMATE_PAGEVIEWS = 4;
        const double PERCENT_OF_PAGEVIEWS = 0.1;
        const double AD_UNIT_CPM = 0.03;
        const double AVERAGE_DAYS_IN_YEAR = 365.2425;
        public EstimatorUniqueData EstimatorUniqueData { get; set; }
        public Estimator(int alexaRank)
        {
            if (alexaRank > 0)
            {
                this.alexa = alexaRank;
            }
            else
            {
                this.alexa = 999999999;
            }
            EstimatorUniqueData _obj = new EstimatorUniqueData();
            _obj.EstimatedUniqueDailyVisitors = getEstimatedUniqueDailyVisitors();
            _obj.EstimatedUniqueMonthlyVisitors = getEstimatedUniqueMonthlyVisitors();
            _obj.EstimatedUniqueYearlyVisitors = getEstimatedUniqueYearlyVisitors();
            _obj.EstimatedDailyAdsRevenue = getEstimatedDailyAdsRevenue();
            _obj.EstimatedMonthlyAdsRevenue = getEstimatedMonthlyAdsRevenue();
            _obj.EstimatedYearlyAdsRevenue = getEstimatedYearlyAdsRevenue();
            _obj.EstimatedDailyPageViews = getEstimatedDailyPageViews();
            _obj.EstimatedMonthlyPageViews = getEstimatedMonthlyPageViews();
            _obj.EstimatedYearlyPageViews = getEstimatedYearlyPageViews();
            EstimatorUniqueData = _obj;
        }

        protected double getEstimatedUniqueDailyVisitors()
        {
            return Math.Ceiling(MAX_UNIQUE_VISITORS_PER_DAY * Math.Pow(this.alexa, POWER));
        }

        protected double getEstimatedUniqueMonthlyVisitors()
        {
            return Math.Ceiling(getEstimatedUniqueDailyVisitors() * AVERAGE_DAYS_IN_MONTH);
        }

        protected double getEstimatedUniqueYearlyVisitors()
        {
            return Math.Ceiling(getEstimatedUniqueDailyVisitors() * AVERAGE_DAYS_IN_YEAR);
        }

        protected double getEstimatedDailyAdsRevenue()
        {
            return Math.Ceiling(getPercentOfPageViews() * AD_UNIT_CPM);
        }

        protected double getEstimatedMonthlyAdsRevenue()
        {
            return Math.Ceiling(getEstimatedDailyAdsRevenue() * AVERAGE_DAYS_IN_MONTH);
        }

        protected double getEstimatedYearlyAdsRevenue()
        {
            return Math.Ceiling(getEstimatedDailyAdsRevenue() * AVERAGE_DAYS_IN_YEAR);
        }

        protected double getEstimatedDailyPageViews()
        {
            return Math.Ceiling(getEstimatedUniqueDailyVisitors() * ESTIMATE_PAGEVIEWS);
        }

        protected double getEstimatedMonthlyPageViews()
        {
            return Math.Ceiling(getEstimatedDailyPageViews() * AVERAGE_DAYS_IN_MONTH);
        }

        protected double getEstimatedYearlyPageViews()
        {
            return Math.Ceiling(getEstimatedDailyPageViews() * AVERAGE_DAYS_IN_YEAR);
        }

        private double getPercentOfPageViews()
        {
            return Math.Ceiling(getEstimatedDailyPageViews() * PERCENT_OF_PAGEVIEWS);
        }
    }

    public class EstimatorUniqueData
    {
        public double EstimatedUniqueDailyVisitors { get; set; }
        public double EstimatedUniqueMonthlyVisitors { get; set; }
        public double EstimatedUniqueYearlyVisitors { get; set; }
        public double EstimatedDailyAdsRevenue { get; set; }
        public double EstimatedMonthlyAdsRevenue { get; set; }
        public double EstimatedYearlyAdsRevenue { get; set; }
        public double EstimatedDailyPageViews { get; set; }
        public double EstimatedMonthlyPageViews { get; set; }
        public double EstimatedYearlyPageViews { get; set; }
    }
}