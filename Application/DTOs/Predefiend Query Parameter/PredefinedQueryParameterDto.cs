namespace DTOs.Predefiend_Query_Parameter
{
  
    public class PredefinedQueryParameterDto
    {
        /// <summary>
        /// Gets or sets the unique identifier of the parameter.
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the predefined query to which this parameter belongs.
        /// </summary>
        public int PredefinedQueriesID { get; set; }

        /// <summary>
        /// Gets or sets the name of the parameter as it appears in the SQL query.
        /// </summary>
        public string? ParamName { get; set; }

        /// <summary>
        /// Gets or sets the type of the field (e.g., text, number, dropdown) represented by its numeric ID.
        /// </summary>
        public int FieldType { get; set; }

        /// <summary>
        /// Gets or sets the description explaining the purpose or usage of the parameter.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the default value assigned to the parameter when no value is provided.
        /// </summary>
        public string? DefaultValue { get; set; }

        /// <summary>
        /// Gets or sets the value indicating whether this parameter should be merged with another parameter.
        /// </summary>
        public string? MergeWith { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this parameter is missing or not supplied during execution.
        /// </summary>
        public bool MissingParameter { get; set; }
        /// <summary>
        /// Save the list of detail query ids associated with this parameter, if any.
        /// </summary>
        public List<int>? DetailQueryIds { get; set; }



    }
}
