using Entities.Enums;

namespace DTOs.PredefindQuery
{
    public class PredefinedQueryGridDto
    {
         /// <summary>
        /// Unique identifier for the predefined query.
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Display name of the predefined query.
        public string Name { get; set; } = "";
        /// <summary>
        /// The dynamic SQL query string (must be a SELECT query).
        /// </summary>
        public string DynamicQuery { get; set; } = "";
        /// <summary>
        /// Indicates the type/category of the query (e.g., report, export, KPI).
        /// </summary>
        public int QueryTypeId { get; set; }
        /// <summary>
        /// Gets or sets the name of the query type.
        /// </summary>
        public string? QueryTypeName { get; set; }
        /// <summary>
        /// check for hashchildren to determine if this query has child queries or not, if detail query ids list is null or empty then it doesn't have child queries, otherwise it has child queries.
        /// </summary>
        public bool HasChildren { get; set; }


        /// <summary>0 = NotSet, 1 = Header, 2 = Detail</summary>
        public QueryRoleEnum QueryRole { get; set; }
    }
}