using ComponentSpace.Saml2.Configuration;
using Entities.Models.SSOSettings;
using Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Cryptography.X509Certificates;



namespace Services
{
    public static class SamlServiceProvider
    {
        public static IServiceCollection AddDynamicSaml(this IServiceCollection services, IConfiguration configuration)
        {
            var enableSaml = configuration.GetValue<bool>("SamlSettings:EnableSaml");

            if (!enableSaml)
                return services;

            services.AddSaml(); // ✅ no config here

            return services;
        }

    }
}