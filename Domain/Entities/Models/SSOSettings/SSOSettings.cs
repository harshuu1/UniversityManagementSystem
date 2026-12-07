using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models.SSOSettings
{
    public class SSOSettingsModel : CommonFields
    {
        public int Id { get; set; }
        public string? CertificateStoreLocation { get; set; }
        public string? CertificateThumbprint { get; set; }
        public bool? ApplySingleSignOnForAllUsers { get; set; }
        public bool? AllowCustomUrlLogin { get; set; }

        public string? Password { get; set; }
        public IFormFile? CertificateFile { get; set; }

    }
}
