using Entities.Enums;

namespace Entities.Models.PredefinedQuery
{
    /// <summary>
    /// Represents a predefined SQL query along with metadata and pagination configuration.
    /// </summary>
    public class PredefinedQueryModel : CommonFields
    {
        /// <summary>
        public int ID { get; set; }

        /// <summary>
        /// Display name of the predefined query.
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// Description of where and how the query is used.
        /// </summary>
        public string? UsageDescription { get; set; }

        /// <summary>
        /// Descriptive text explaining the purpose or logic of the query.
        /// </summary>
        public string? QueryDescription { get; set; }

        /// <summary>
        /// The dynamic SQL query string (must be a SELECT query).
        /// </summary>
        public string? DynamicQuery { get; set; }

        /// <summary>
        /// Indicates the type/category of the query (e.g., report, export, KPI).
        /// </summary>
        public int QueryTypeId { get; set; }

        /// <summary>
        /// Page number for paginated query execution.
        /// </summary>
        public int? PageOffSet { get; set; }

        /// <summary>
        /// Number of records per page for paginated query execution.
        /// </summary>
        public int? PageSize { get; set; }

        /// <summary>
        /// Gets or sets the numeric value associated with this item.
        /// </summary>
        public int Value { get; set; }

        /// <summary>
        /// Gets or sets the name of the query type.
        /// </summary>
        public string? queryTypeName { get; set; }

        /// <summary>
        /// Gets or sets the display text for this item.
        /// </summary>
        public string? Text { get; set; }

        /// Save the parent query id if this query is a detail query, otherwise null.
        public int? ParentId { get; set; }
        /// <summary>
        /// save the list of detail query ids associated with this parameter, if any.
        /// </summary>
        public List<int>? DetailQueryIds { get; set; }

        /// <summary>
        /// Role of this query when QueryTypeId = Reports.
        /// 0 = NotSet, 1 = Header, 2 = Detail
        /// </summary>
        public QueryRoleEnum QueryRole { get; set; } = 0;
    }

    public class PredefinedQueryUsageDtoModel
    {
        /// <summary>
        /// List of PDF reports referencing this predefined query.
        /// </summary>
        public List<ReferenceLinkDto> PdfReports { get; set; } = new();

        /// <summary>
        /// List of notification templates referencing this predefined query.
        /// </summary>
        public List<ReferenceLinkDto> Notifications { get; set; } = new();

        /// <summary>
        /// List of KPI configurations referencing this predefined query.
        /// </summary>
        public List<ReferenceLinkDto> KPIs { get; set; } = new();
        /// <summary>
        /// Gets or sets the list of chart reference links associated with the item.
        /// </summary>
        public List<ReferenceLinkDto> Charts { get; set; } = new();
        /// <summary>
        /// Gets or sets the list of predefined parameter reference links associated with the item.
        /// </summary>
        public List<ReferenceLinkDto> PredefinedParameters { get; set; } = new();

        /// <summary>List of email templates.</summary>
        public List<ReferenceLinkDto> EmailTemplates { get; set; } = new();

        /// <summary>List of file integrations.</summary>
        public List<ReferenceLinkDto> FileIntegrations { get; set; } = new();

        /// <summary>List of REST push integrations.</summary>
        public List<ReferenceLinkDto> RestPushIntegrations { get; set; } = new();

        /// <summary>List of references linked as header.</summary>
        public List<ReferenceLinkDto> LinkedAsHeader { get; set; } = new();

        /// <summary>List of references linked as detail.</summary>
        public List<ReferenceLinkDto> LinkedAsDetail { get; set; } = new();

    }

    public class ReferenceLinkDto
    {
        /// <summary>
        /// Name of the module or entity where the query is referenced.
        /// </summary>
        public string? Name { get; set; }

        /// <summary>Type of reference (e.g., PDF Report, Notification, KPI).</summary>
        public string? Type { get; set; }

        /// <summary>
        /// Optional sub-type for additional context.
        /// For PDF Reports: "Header" or "Detail" to indicate how the query is used.
        /// </summary>
        public string? SubType { get; set; }
    }
}
