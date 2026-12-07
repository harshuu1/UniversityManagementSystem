using Entities.Models.Services;
using Infrastructure.DataProtection;
using Interfaces;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Services;

public static class TwoFactorServiceExtensions
{
    public static IServiceCollection AddTwoFactorProvider(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var appName = configuration["TwoFactor:AppName"]
                      ?? configuration["AppName"]
                      ?? "TechAhir";

        // Data Protection — Dapper/SQL key storage 
        services.AddSingleton<DapperXmlRepository>();

        services.AddDataProtection()
            .SetApplicationName(appName);

        services.AddOptions<KeyManagementOptions>()
            .Configure<DapperXmlRepository>((options, repo) =>
            {
                options.XmlRepository = repo;
            });

        // Core singletons / caches 
        services.AddMemoryCache();
        services.AddSingleton<TotpSecretProtector>();
        services.AddSingleton<TotpReplayPreventer>();
        services.AddScoped<TotpAttemptTracker>();
        services.AddSingleton<SetupSmsOtpCache>();
        services.AddSingleton<SetupResendCooldownCache>();
        services.AddSingleton<SmsProviderBackoffCache>();

        //  Email 
        services.Configure<SmtpSettings>(configuration.GetSection("MailSettings"));
        services.AddScoped<IEmailService, EmailService>();

        //  Provider selection
        // Twilio: OTP via Twilio Verify API, TOTP via TotpBase
        services.AddScoped<TwilioOtpDeliveryService>();
        services.AddScoped<DbOtpDeliveryService>();
        services.AddScoped<ITwoFactorProvider, TwilioTwoFactorProvider>();
        

        return services;
    }
}