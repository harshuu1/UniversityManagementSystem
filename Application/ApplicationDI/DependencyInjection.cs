using Application.AuditResolver;
using Application.Modules.AppUser.Handler;
using Application.Modules.Document.Handler;
using Application.Modules.Link.Handler;
using Application.Modules.Notification.Handler;
using Microsoft.Extensions.DependencyInjection;
using Services;

namespace ApplicationDI
{
    public static class ApplicationDependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssemblyContaining<GetAllAppUsersHandler>();
                cfg.RegisterServicesFromAssemblyContaining<GetAllNotificationsHandler>();
                cfg.RegisterServicesFromAssemblyContaining<GetAllLinksHandler>();
                cfg.RegisterServicesFromAssemblyContaining<CreateDocumentHandler>();
            });

            services.AddScoped<IXmlIntegrationValidationService, XmlIntegrationValidationService>();
            services.AddTransient(typeof(AuditResolver<,>));

            services.AddAutoMapper(cfg =>
            {
                cfg.AllowNullCollections = true;
            }, typeof(Mappings.Role.RoleProfile).Assembly);

            return services;
        }
    }
}
