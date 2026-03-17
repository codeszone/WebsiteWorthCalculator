using Microsoft.AspNetCore.Mvc;
using System.ServiceModel.Syndication;
using MrSitePrice.Net8.Constants;

namespace MrSitePrice.Net8.Services.Feed
{
    public interface IFeedService
    {
        Task<SyndicationFeed> GetFeed(CancellationToken cancellationToken);
        Task PublishUpdate();
    }

    public sealed class FeedService : IFeedService
    {
        private const string FeedId = "[INSERT GUID HERE]";
        private const string PubSubHubbubHubUrl = "https://pubsubhubbub.appspot.com/";

        private readonly HttpClient _httpClient;
        private readonly IUrlHelper _urlHelper;

        public FeedService(IUrlHelper urlHelper)
        {
            _urlHelper = urlHelper;
            _httpClient = new HttpClient();
        }

        public async Task<SyndicationFeed> GetFeed(CancellationToken cancellationToken)
        {
            SyndicationFeed feed = new SyndicationFeed()
            {
                Id = FeedId,
                Title = SyndicationContent.CreatePlaintextContent(Application.Name),
                Items = await GetItems(cancellationToken),
                Description = SyndicationContent.CreatePlaintextContent("This is the MRSitePrice feed description."),
                LastUpdatedTime = DateTimeOffset.Now,
                Copyright = SyndicationContent.CreatePlaintextContent($"© {DateTime.Now.Year} - {Application.Name}"),
                Language = "en-GB"
            };

            feed.Links.Add(SyndicationLink.CreateSelfLink(
                new Uri(_urlHelper.RouteUrl(HomeControllerRoute.GetFeed) ?? string.Empty, UriKind.RelativeOrAbsolute)));

            feed.Links.Add(SyndicationLink.CreateAlternateLink(
                new Uri(_urlHelper.RouteUrl(HomeControllerRoute.GetIndex) ?? string.Empty, UriKind.RelativeOrAbsolute)));

            feed.Links.Add(new SyndicationLink(new Uri(PubSubHubbubHubUrl), "hub", null, null, 0));

            feed.Authors.Add(GetPerson());

            return feed;
        }

        public Task PublishUpdate()
        {
            return _httpClient.PostAsync(
                PubSubHubbubHubUrl,
                new FormUrlEncodedContent(
                    new KeyValuePair<string, string>[]
                    {
                        new KeyValuePair<string, string>("hub.mode", "publish"),
                        new KeyValuePair<string, string>(
                            "hub.url",
                            _urlHelper.RouteUrl(HomeControllerRoute.GetFeed) ?? string.Empty)
                    }));
        }

        private SyndicationPerson GetPerson()
        {
            return new SyndicationPerson()
            {
                Name = "Ankit Aggarwal",
                Uri = "http://MRSitePrice.com",
                Email = "MRSitePrice@gmail.com"
            };
        }

        private async Task<List<SyndicationItem>> GetItems(CancellationToken cancellationToken)
        {
            List<SyndicationItem> items = new List<SyndicationItem>();
            // Logic to fetch items from database should go here
            return await Task.FromResult(items);
        }
    }
}