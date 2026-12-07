using System.ComponentModel.DataAnnotations;

namespace DTOs.XmlIntegration
{
    public class XmlIntegrationDetailDTO
    {
        /// <summary> The unique ID of XmlIntegration detail.</summary>
        public int? ID { get; set; }

        /// <summary> The HeaderConfigurationID of XmlIntegration.</summary>
        public int HeaderConfigurationID { get; set; }

        /// <summary> The FileFieldName of XmlIntegration.</summary>
        public string? FileFieldName { get; set; }

        /// <summary> The FieldDefinitionID of XmlIntegration.</summary>
        public int? FieldDefinitionID { get; set; }

        /// <summary> The FieldDefinitionName of XmlIntegration.</summary>
        public string? FieldDefinationName { get; set; }

        [Required(ErrorMessage = "Entity is required.")]
        /// <summary> The EntityId of XmlIntegration.</summary>
        public int EntityId { get; set; }

        /// <summary> The DetailEntity of XmlIntegration.</summary>
        public int? DetailEntity { get; set; }

        /// <summary> The collection of DetailEntity IDs.</summary>
        public List<int>? DetailEntityId { get; set; }

        /// <summary> The DetailEntityName of XmlIntegration.</summary>
        public string? DetailEntityName { get; set; }
  
        /// <summary> The DetailFieldId of XmlIntegration.</summary>
        public int? DetailFieldId { get; set; }

        /// <summary> The EntityName of XmlIntegration.</summary>
        public string? EntityName { get; set; }

        /// <summary> The DetailFieldName of XmlIntegration.</summary>
        public string? DetailFieldName { get; set; }
    }
}
