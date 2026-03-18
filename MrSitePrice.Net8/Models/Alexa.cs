namespace MrSitePrice.Net8.Models
{
    public class Alexa
    {
        public string ClaimedDate { get; set; } = string.Empty;
        public int? LinksIn { get; set; } = 0;
        public int? RankDelta { get; set; } = 0;
        public int? ReachRank { get; set; } = 0;
        public int? TrafficRank { get; set; } = 0;
    }
}