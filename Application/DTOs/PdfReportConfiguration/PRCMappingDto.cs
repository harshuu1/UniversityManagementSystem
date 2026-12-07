using Entities.Models.Request;

namespace DTOs.PdfReportConfiguration
{
    public class PRCMappingDto
    {
        /// <summary>The unique id of the mapping.</summary>
        public int ID { get; set; }

        /// <summary>The report id associated with this mapping.</summary>
        public int ReportId { get; set; }

        /// <summary>The entity id for this mapping.</summary>
        public int? EntityId { get; set; }

        /// <summary>The detail entity id for this mapping.</summary>
        public int? DetailEntityId { get; set; }

        /// <summary>The query id for this mapping.</summary>
        public int? QueryId { get; set; }

        /// <summary>The detail query id for this mapping.</summary>
        public int? DetailQueryId { get; set; }

        /// <summary>The name of the mapped entity.</summary>
        public string? EntityName { get; set; }

        /// <summary>The name of the mapped detail entity.</summary>
        public string? DetailEntityName { get; set; }

        /// <summary>The name of the mapped query.</summary>
        public string? QueryName { get; set; }

        /// <summary>The name of the mapped detail query.</summary>
        public string? DetailQueryName { get; set; }

        /// <summary>The PDF field name for field mapping.</summary>
        public string? PdfFieldName { get; set; }

        /// <summary>The entity field id for field mapping.</summary>
        public int? EntityFieldId { get; set; }

        /// <summary>The table field name for field mapping.</summary>
        public string? TableFieldName { get; set; }

        /// <summary>The query field name for field mapping.</summary>
        public string? QueryFieldName { get; set; }

        /// <summary>The list of detail entity ids for saving.</summary>
        public List<int>? DetailEntityIds { get; set; }

        /// <summary>The list of detail entity mappings.</summary>
        public List<PRCMappingDto>? DetailEntities { get; set; }

        /// <summary>The mapping type — Query or Entity.</summary>
        public string MappingType => QueryId.HasValue ? "Query" : "Entity";
    }

    /// <summary>Represents a field extracted from a PDF form.</summary>
    public class PdfFieldDto
    {
        /// <summary>The unique id of the PDF field.</summary>
        public int FieldId { get; set; }

        /// <summary>The name of the PDF field.</summary>
        public string FieldName { get; set; } = string.Empty;

        /// <summary>The corresponding table field name.</summary>
        public string? TableFieldName { get; set; }
    }

    /// <summary>Request model for paginated field mapping queries.</summary>
    public class FieldMappingRequest : Request
    {
        /// <summary>The report id to filter field mappings.</summary>
        public int ReportId { get; set; }

        /// <summary>The tab index for field mapping display.</summary>
        public int TabIndex { get; set; } = 0;

        /// <summary>The detail entity id filter.</summary>
        public int? DetailEntityId { get; set; }

        /// <summary>The detail query id filter.</summary>
        public int? DetailQueryId { get; set; }
    }

    /// <summary>Represents an entity used in PDF report configuration.</summary>
    public class PdfEntityDto
    {
        /// <summary>The unique id of the entity.</summary>
        public int ID { get; set; }

        /// <summary>The name of the entity.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>The parent id of the entity.</summary>
        public int? ParentId { get; set; }
    }
}