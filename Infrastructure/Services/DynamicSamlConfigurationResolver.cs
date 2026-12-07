using System.Security.Cryptography.X509Certificates;
using ComponentSpace.Saml2.Configuration;
using ComponentSpace.Saml2.Configuration.Resolver;
using Entities.Models.SSOSettings;
using Interfaces;
using Microsoft.Extensions.Configuration;
using Services;

public class DynamicSamlConfigurationResolver : ISamlConfigurationResolver
{
    private readonly ISSOConfiguration _ssoRepo;
    private readonly FileService _fileService;
    private readonly IConfiguration _configuration;

    public DynamicSamlConfigurationResolver(
        ISSOConfiguration ssoRepo,
        FileService fileService,
        IConfiguration configuration)
    {
        _ssoRepo = ssoRepo;
        _fileService = fileService;
        _configuration = configuration;
    }

    //  ONLY place where DB is called
    private async Task<(LocalServiceProviderConfiguration, PartnerIdentityProviderConfiguration)> BuildAsync(string configurationName)
    {
        var apiUrl = _configuration["BackendApiUrl"];

        var ssoConfigs = await _ssoRepo.GetAllSSOConfigurationAsync();
        var settings = (await _ssoRepo.GetSSOSettingConfigurationAsync())?.FirstOrDefault();

        var item = ssoConfigs.FirstOrDefault(x => x.IsEnable && $"SP-{x.Id}" == configurationName);

        if (item == null)
            throw new Exception("SSO config not found");

        Certificate? spCertificate = null;

        if (settings != null)
        {
            spCertificate = BuildCertificate(settings);
        }

        var localSP = new LocalServiceProviderConfiguration
        {
            Name = apiUrl,
            AssertionConsumerServiceUrl = $"{apiUrl}/saml/acs",
            SingleLogoutServiceUrl = $"{apiUrl}/saml/SingleLogoutService",
            LocalCertificates = spCertificate != null
                ? new List<Certificate> { spCertificate }
                : new List<Certificate>()
        };

        var partnerIdp = new PartnerIdentityProviderConfiguration
        {
            Name = item.IDPUrl,
            SingleSignOnServiceUrl = item.SSOServiceUrl,
            SingleLogoutServiceUrl = "https://integrator-6771725.okta.com/app/integrator-6771725_clientappsso_1/exk10lni7que5Z6XL698/slo/saml",          
            WantAssertionSigned = item.WantAssertionSigned ?? false,
            WantAssertionEncrypted = item.WantAssertionEncrypted ?? false,
            SignLogoutRequest = item.IsSignLogoutRequest ?? false,
            SignLogoutResponse = item.WantLogoutResponseSigned ?? false,
            SignAuthnRequest = item.IsSignAuthRequest ?? false,
            NameIDFormat = "urn:oasis:names:tc:SAML:1.1:nameid-format:emailAddress",
            //SingleLogoutServiceBinding = "urn:oasis:names:tc:SAML:2.0:bindings:HTTP-Redirect",
            PartnerCertificates =
                string.IsNullOrWhiteSpace(item.CertificateFileName)
                ? new List<Certificate>()
                : new List<Certificate>
                {
                    new Certificate
                    {
                        FileName = _fileService.GetFullPath("Documents", item.CertificateFileName)
                    }
                }
        };

        return (localSP, partnerIdp);
    }

    // ✅ REQUIRED METHODS (minimal logic)

    public async Task<LocalServiceProviderConfiguration> GetLocalServiceProviderConfigurationAsync(string configurationName)
    {
        var result = await BuildAsync(configurationName);
        return result.Item1;
    }

    public async Task<PartnerIdentityProviderConfiguration> GetPartnerIdentityProviderConfigurationAsync(string configurationName, string partnerName)
    {
        var result = await BuildAsync(configurationName);
        return result.Item2;
    }

    public async Task<IList<string>> GetPartnerIdentityProviderNamesAsync(string configurationName)
    {
        var result = await BuildAsync(configurationName);
        return new List<string> { result.Item2.Name };
    }

    public async Task<bool> IsLocalServiceProviderAsync(string configurationName)
    {
        var ssoConfigs = await _ssoRepo.GetAllSSOConfigurationAsync();
        return ssoConfigs.Any(x => $"SP-{x.Id}" == configurationName);
    }


    // NOT USED -- keep minimal

    public Task<bool> IsLocalIdentityProviderAsync(string configurationName)
        => Task.FromResult(false);

    public Task<IList<string>> GetPartnerServiceProviderNamesAsync(string configurationName)
    {
        return Task.FromResult<IList<string>>(new List<string>());
    }

    public Task<PartnerServiceProviderConfiguration> GetPartnerServiceProviderConfigurationAsync(string configurationName, string partnerName)
        => throw new NotImplementedException();

    public Task<LocalIdentityProviderConfiguration> GetLocalIdentityProviderConfigurationAsync(string configurationName)
        => throw new NotImplementedException();

    // ================= CERT =================

    private Certificate BuildCertificate(SSOSettingsModel settings)
    {
        if (!string.IsNullOrWhiteSpace(settings.CertificateThumbprint))
        {
            return new Certificate
            {
                Thumbprint = settings.CertificateThumbprint,
                StoreName = StoreName.My.ToString(),
                StoreLocation = StoreLocation.LocalMachine.ToString(),
            };
        }

        if (!string.IsNullOrWhiteSpace(settings.CertificateStoreLocation))
        {
            var fullPath = _fileService.GetFullPath("Documents", settings.CertificateStoreLocation);

            return new Certificate
            {
                FileName = fullPath,
                Password = settings.Password
            };
        }

        throw new Exception("Certificate config missing");
    }
}