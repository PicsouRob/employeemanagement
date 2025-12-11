
using System.Net;
using Application.Interfaces.Services;
using Application.Services;

namespace WebUi
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPresentation(this IServiceCollection services)
        {
            // Servicios
            services.AddHttpClient<IApiService, ApiService>(client =>
            {
                client.BaseAddress = new Uri("http://localhost:5193");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            }).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                UseCookies = true,
                CookieContainer = new CookieContainer()
            });

            services.AddHttpContextAccessor();

            services.AddScoped<IApiService, ApiService>();

            return services;
        }
    }
}
