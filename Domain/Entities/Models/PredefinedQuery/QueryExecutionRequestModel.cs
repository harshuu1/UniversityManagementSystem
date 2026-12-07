namespace Entities.Models.PredefinedQuery
{
    /// <summary>
    /// Represents a request model for executing a predefined SQL query,
    /// including pagination details and dynamic parameter values.
    /// </summary>
    public class QueryExecutionRequestModel
    {
        /// <summary>
        /// The current page number requested for the query results.
        /// </summary>
        public int PageNumber;

        /// <summary>
        /// The identifier of the predefined query to execute.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The page offset used for calculating result position. 
        /// Defaults to <c>1</c>.
        /// </summary>
        public int PageOffset { get; set; } 

        /// <summary>
        /// The number of records to return per page. 
        /// Defaults to <c>10</c>.
        /// </summary>
        public int PageSize { get; set; } 

        /// <summary>
        /// A key-value collection of parameter names and their corresponding
        /// user-provided values for executing the dynamic query.
        /// </summary>
        public Dictionary<string, string> Parameters { get; set; }
            = new Dictionary<string, string>();


    }

}
