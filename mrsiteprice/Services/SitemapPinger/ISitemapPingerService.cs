namespace mrsiteprice.Services
{
    using System.Threading.Tasks;

    public interface ISitemapPingerService
    {
        Task PingSearchEngines();
    }
}