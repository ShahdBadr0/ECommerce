using Services;
using Services.Abstraction;
using Shared;

namespace ECommerce.API.Extensions
{
    public static class CoreServicesExtentions
    {
        // builder.services  // Extension Method
        public static IServiceCollection AddCoreServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IServiceManager, ServiceManager>();
            services.AddAutoMapper(typeof(AssemplyReference).Assembly);
            services.Configure<JwtOptions>(configuration.GetSection("JwtOptions"));  //link the type of JwtOptions to the section in appsettings

            return services;
        }
    }
}
