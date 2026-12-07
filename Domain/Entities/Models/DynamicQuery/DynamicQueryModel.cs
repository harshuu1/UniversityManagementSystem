namespace Entities.Models.DynamicQuery
{
    public class DynamicQueryModel
    {
        /// <summary> Represents the SQL query or dynamic query string submitted for execution. </summary>
        public string? Query { get; set; }
    }
    public class QueryResponseModel
    {
        /// <summary> The total number of records returned or affected by the executed query. </summary>
        public int Count { get; set; }
        /// <summary> Holds an error message if query execution fails; otherwise null. </summary>
        public string? Error { get; set; }
    }
}
