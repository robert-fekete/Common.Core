using Common.Core.Log.Configuration;
using Common.Core.Log.Providers;
using Common.Primitives.Log;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Common.Core.Log
{
    public static class ServiceCollectionExtension
    {
        public static void RegisterLogger(this IServiceCollection services, IConfiguration configuration)
        {
            var loggerConfig = new LoggerConfiguration();
            configuration.GetSection("Logging").Bind(loggerConfig);

            services.AddSingleton<ILogger, Logger>();
            if (loggerConfig.Dispatcher is not null)
            {
                services.AddSingleton(loggerConfig.Dispatcher);
                services.AddSingleton<LogProviderFactory>();
                services.AddSingleton<IDispatchingLogger, DispatchingLogger>();
            }
            
            if (loggerConfig.Providers is null)
            {
                return;
            }

            var factory = new LogProviderFactory();
            foreach(var providerConfig in loggerConfig.Providers)
            {
                var provider = factory.CreateLogProvider(providerConfig.Type,
                                                         providerConfig.Path,
                                                         providerConfig.Level,
                                                         providerConfig.Rotate,
                                                         providerConfig.MaxLogFiles);

                services.AddSingleton(provider);
                if (provider is ILoggerModel model)
                {
                    services.AddSingleton(model);
                }
            }
        }
    }
}
