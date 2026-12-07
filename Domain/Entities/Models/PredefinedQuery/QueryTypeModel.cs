namespace Entities.Models.PredefinedQuery
{
    /// <summary>
    /// Represents a type or category of predefined queries,
    /// used to classify or group queries by their purpose or behavior.
    /// </summary>
    public class QueryTypeModel
    {
        /// <summary>
        /// Unique identifier for the query type.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Display name of the query type.
        /// </summary>
        public string? Name { get; set; }
    }
}
