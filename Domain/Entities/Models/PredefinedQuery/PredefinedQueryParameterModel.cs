namespace Entities.Models.PredefinedQuery
{
    /// <summary>
    /// Represents a parameter used within a predefined SQL query, 
    /// including metadata such as type, default values, and merge behavior.
    /// </summary>
    public class PredefinedQueryParameterModel:CommonFields
    {
        /// <summary>
        /// Unique identifier for the parameter.
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// Identifier of the predefined query to which this parameter belongs.
        /// </summary>
        public int PredefinedQueriesID { get; set; }

        /// <summary>
        /// Name of the parameter used inside the SQL query.
        /// </summary>
        public string? ParamName { get; set; }

        /// <summary>
        /// Type of the field (e.g., text, number, date, dropdown). 
        /// Usually maps to enum values defining supported parameter types.
        /// </summary>
        public int FieldType { get; set; }

        /// <summary>
        /// Description or usage notes for the parameter.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Default value of the parameter, if applicable.
        /// </summary>
        public string? DefaultValue { get; set; }

        /// <summary>
        /// Optional name of another parameter this one should merge with 
        /// (used when combining multiple parameter values).
        /// </summary>
        public string? MergeWith { get; set; }

        /// <summary>
        /// Indicates whether the parameter is missing or not provided 
        /// when executing the query.
        /// </summary>
        public bool MissingParameter { get; set; }
        /// <summary>
        ///Details query ids associated with this parameter, if any.
        /// </summary>
        public List<int>? DetailQueryIds { get; set; }

    }

    /// <summary>
    /// Represents a complete predefined query model along with its parameter list.
    /// </summary>
    public class PredefinedModel
    {
        /// <summary>
        /// List of parameters required by the predefined query.
        /// </summary>
        public List<PredefinedQueryParameterModel>? parameters { get; set; }

        /// <summary>
        /// Main predefined query information including metadata, descriptions, and SQL body.
        /// </summary>
        public PredefinedQueryModel? predefinedQuery { get; set; }

        /// <summary>
        ///Details query ids associated with this parameter, if any.
        /// </summary>
        public List<int>? DetailQueryIds { get; set; }

    }
}
