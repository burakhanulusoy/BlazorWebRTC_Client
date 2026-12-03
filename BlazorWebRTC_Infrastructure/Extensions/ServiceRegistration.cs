using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorWebRTC_Infrastructure.Extensions
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            // Singleton: tek bir liste, bütün baðlantýlar paylaþýyor
            services.AddSingleton<IPresenceTracker, PresenceTracker>();

            services.AddSingleton<ICallTracker, CallTracker>();
            return services;
        }
    }
}