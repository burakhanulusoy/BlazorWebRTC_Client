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

            return services;
        }
    }
}