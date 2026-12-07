using Entities.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models.SSOConfiguration
{
    public class SSOConfigurationModel : CommonFields
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string IDPUrl { get; set; } = null!;
        public string SSOServiceUrl { get; set; } = null!;
        public string? SSOImagePath { get; set; }
        public string? CertificateFileName { get; set; }
        public IFormFile? CertificateFile { get; set; }

        public IFormFile? SSOImageFile { get; set; }

        public bool? IsSignAuthRequest { get; set; }
        public bool? IsSignLogoutRequest { get; set; }
        public bool? WantAssertionSigned { get; set; }
        public bool? WantAssertionEncrypted { get; set; }
        public bool? WantLogoutResponseSigned { get; set; }
        public bool IsEnable { get; set; }

        public IFormFile? MetadataFile { get; set; }

    }

  

}
