using Microsoft.AspNetCore.Http;
using System.Text.Json.Serialization;

namespace DTOs.SSOSettings
{
    public class SSOSettingsDto
    {

        public int Id { get; set; }

        public string? CertificateStoreLocation { get; set; }
        public string? CertificateThumbprint { get; set; }
        public bool? ApplySingleSignOnForAllUsers { get; set; }
        public bool? AllowCustomUrlLogin { get; set; }

        public string? Password { get; set; }

        [JsonIgnore]
        public IFormFile? CertificateFile { get; set; }
    }
}
