using Common.Core.Log.Configuration;
using Common.Primitives.Log;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Common.Core.Log
{
    public static class ServiceCollectionExtension
    {
        // TODO Move log to Core
        public static void RegisterLogger(this IServiceCollection services, IConfiguration configuration)
        {
            var loggerConfig = new LoggerConfiguration();
            configuration.GetSection("Logging").Bind(loggerConfig);

            services.AddSingleton<ILogger, Logger>();
            foreach(var provider in loggerConfig.GetLogProviders())
            {
                services.AddSingleton(provider);
                if (provider is ILoggerModel model)
                {
                    services.AddSingleton(model);
                }
            }
        }
    }
}
