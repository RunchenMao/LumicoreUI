using Lumicore.Services;
using Lumicore_Service.Config;
using Microsoft.Extensions.Options;

namespace Lumicore_UI_Blazor.ProgramExtension
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddLumicoreServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // 配置
            services.Configure<ApiEndpointOptions>(
                configuration.GetSection("ApiEndpoints"));

            // HttpClient + ApiService
            services.AddHttpClient<ApiService>((sp, client) =>
            {
                var options =
                    sp.GetRequiredService<
                        IOptions<ApiEndpointOptions>>();

                client.BaseAddress =
                    new Uri(options.Value.MainApi);
            });

            return services;
        }


    }
}
