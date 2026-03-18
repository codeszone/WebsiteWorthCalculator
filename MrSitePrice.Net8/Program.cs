using MrSitePrice.Net8.Data.Interfaces;
using MrSitePrice.Net8.Data.Repositories;
using MrSitePrice.Net8.Services.BrowserConfig;
using MrSitePrice.Net8.Services.Cache;
using MrSitePrice.Net8.Services.Feed;
using MrSitePrice.Net8.Services.Logging;
using MrSitePrice.Net8.Services.Manifest;
using MrSitePrice.Net8.Services.OpenSearch;
using MrSitePrice.Net8.Services.Robots;
using MrSitePrice.Net8.Services.Sitemap;
using MrSitePrice.Net8.Services.SitemapPinger;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddMemoryCache();

// Register Services
builder.Services.AddScoped<ILoggingService, LoggingService>();
builder.Services.AddSingleton<ICacheService, CacheService>();
builder.Services.AddScoped<IBrowserConfigService, BrowserConfigService>();
builder.Services.AddScoped<IFeedService, FeedService>();
builder.Services.AddScoped<IManifestService, ManifestService>();
builder.Services.AddScoped<IOpenSearchService, OpenSearchService>();
builder.Services.AddScoped<IRobotsService, RobotsService>();
builder.Services.AddScoped<ISitemapService, SitemapService>();
builder.Services.AddScoped<ISitemapPingerService, SitemapPingerService>();

// Register Repository
builder.Services.AddScoped<ISeoRepository, SeoRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
