namespace mrsiteprice.Services
{
    public interface ISitemapService
    {
        string GetSitemapXml(int? index = null);
    }
}
