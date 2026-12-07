using Entities.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DTOs.SSOConfiguration
{
    public class SSOConfigurationDto
    {
        public int Id { get; set; }

        //   [Required(ErrorMessage = "ProviderName is required")]
        [Required]
        public string Name { get; set; }

        //   [Required(ErrorMessage = "IDPUrl is required")]


        public string IDPUrl { get; set; }
        //   [Required(ErrorMessage = "SSOServiceUrl is required")]
        public string SSOServiceUrl { get; set; }
        public bool IsEnable { get; set; }
        public bool? IsSignAuthRequest { get; set; }
        public bool? IsSignLogoutRequest { get; set; }
        public bool? WantAssertionSigned { get; set; }
        public bool? WantAssertionEncrypted { get; set; }
        public bool? WantLogoutResponseSigned { get; set; }
        public string? SSOImagePath { get; set; }
        public string? CertificateFileName { get; set; }

        [JsonIgnore]
        public IFormFile? SSOImageFile { get; set; }

        [JsonIgnore]
        public IFormFile? CertificateFile { get; set; }
    }

    
}
