using ComponentSpace.Saml2;
using ComponentSpace.Saml2.Events;

namespace Services
{
    public class DummySamlService : ISamlServiceProvider
    {
        // Events can be left null safely
        public ISamlServiceProviderEvents Events { get; set; } = null!; 

        public Task ClearSessionAsync(string? partnerName = null) => Task.CompletedTask;

        public Task<ISsoStatus?> GetStatusAsync() => Task.FromResult<ISsoStatus?>(null);

        public Task InitiateSloAsync(string? partnerName = null, string? logoutReason = null, string? relayState = null)
            => Task.CompletedTask;

        public Task InitiateSsoAsync(string? partnerName = null, string? relayState = null, ISsoOptions? ssoOptions = null)
            => Task.CompletedTask;

        public Task<SamlMessageType> PeekMessageTypeAsync() => Task.FromResult(SamlMessageType.Unknown);

        public Task<ISloResult?> ReceiveSloAsync() => Task.FromResult<ISloResult?>(null);

        public Task<ISpSsoResult?> ReceiveSsoAsync() => Task.FromResult<ISpSsoResult?>(null);

        public Task ResolveArtifactAsync() => Task.CompletedTask;

        public Task SendSloAsync(string? errorMessage = null, string? correlationID = null) => Task.CompletedTask;

        public Task SetConfigurationNameAsync(string? configurationName = null) => Task.CompletedTask;
    }
}