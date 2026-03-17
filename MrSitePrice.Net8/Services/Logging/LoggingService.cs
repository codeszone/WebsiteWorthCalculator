using Microsoft.Extensions.Logging;

namespace MrSitePrice.Net8.Services.Logging
{
    public interface ILoggingService
    {
        void Log(Exception exception);
    }

    public sealed class LoggingService : ILoggingService
    {
        private readonly ILogger<LoggingService> _logger;

        public LoggingService(ILogger<LoggingService> logger)
        {
            _logger = logger;
        }

        public void Log(Exception exception)
        {
            _logger.LogError(exception, "An error occurred");
        }
    }
}