using System.ComponentModel.DataAnnotations;

namespace DTOs.XmlIntegration
{
    public class CheckDuplicateXmlIntegrationDto
    {
        /// <summary> The Id of CheckDuplicateXmlIntegrationDto.</summary>
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        /// <summary> The Name of CheckDuplicateXmlIntegrationDto.</summary>
        public string? Name { get; set; }
    }
}
