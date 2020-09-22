using Common.Core.Email;
using Common.Core.Email.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Common.Core
{
    public static class ServiceCollectionExtensions
    {
        public static void RegisterEmail(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<EmailConfiguration>(configuration.GetSection("Email"));
            services.AddSingleton(sp => sp.GetRequiredService<IOptions<EmailConfiguration>>().Value);

            services.AddSingleton<IEmailAgent, EmailAgent>();
        }
    }
}
