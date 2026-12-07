using Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace DTOs.PredefindQuery
{
    public class PredefinedQueryDto
    {
        /// <summary>
        /// Unique identifier for the predefined query.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Display name of the predefined query.
        [Required(ErrorMessage = "Predefined query name is required")]
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// The dynamic SQL query string (must be a SELECT query).
        /// </summary>
        [Required(ErrorMessage = "Dynamic query is required")]
        public required string DynamicQuery { get; set; }

        /// <summary>
        /// Indicates the type/category of the query (e.g., report, export, KPI).
        /// </summary>
        [Required(ErrorMessage = "Query type is required")]
        public int QueryTypeId { get; set; }

        /// <summary>
        /// Page number for paginated query execution.
        /// </summary>
        //[Required(ErrorMessage = "Page offset is required")]
        public int PageOffSet { get; set; }

        /// <summary>
        /// Number of records per page for paginated query execution.
        /// </summary>
        //[Required(ErrorMessage = "Page size is required")]
        public int PageSize { get; set; }

        /// <summary>
        /// Description of where and how the query is used.
        /// </summary>
        public string? UsageDescription { get; set; }

        /// <summary>
        /// Descriptive text explaining the purpose or logic of the query.
        /// </summary>
        public string? QueryDescription { get; set; }

        /// <summary>
        /// Gets or sets the name of the query type.
        /// </summary>
        public string? QueryTypeName { get; set; }
        /// <summary>
        /// Save the parent query id if this query is a detail query, otherwise null.
        /// </summary>
        public int? ParentId { get; set; }
        /// <summary>
        /// Check for the existence of parent id to determine if this query is a child query or not, if parent id is null then it's not a child query, otherwise it's a child query.
        /// </summary>
        public int? IsChild { get; set; }
        /// <summary>
        /// Save the list of detail query ids associated with this parameter, if any.
        /// </summary>
        public List<int>? DetailQueryIds { get; set; }
        /// <summary>
        /// check for hashchildren to determine if this query has child queries or not, if detail query ids list is null or empty then it doesn't have child queries, otherwise it has child queries.
        /// </summary>
        public bool HasChildren { get; set; }


        /// <summary>
        /// Role of this query when QueryTypeId = Reports.
        /// 0 = NotSet, 1 = Header, 2 = Detail
        /// </summary>
        public QueryRoleEnum QueryRole { get; set; } = 0;

    }

}


