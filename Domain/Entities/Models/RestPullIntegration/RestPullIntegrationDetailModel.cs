namespace Entities.Models.RestPullIntegration
{

    /// <summary>
    /// Represents the detail configuration model for REST Pull Integration field mappings.
    /// This model stores mapping relationships between REST API response fields and database table fields.
    /// </summary>
    public class RestPullIntegrationDetailModel : CommonFields
    {
        /// <summary>
        /// the unique identifier for the REST pull integration detail record.
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// the foreign key reference to the parent RestPullIntegrationHeader record.
        /// </summary>
        public int? HeaderID { get; set; }

        /// <summary>
        /// Gets or sets the JSON response returned from the operation.
        /// </summary>
        public string JsonResponse { get; set; }

        /// <summary>
        /// the field name from the REST API response JSON that will be mapped to database fields.
        /// </summary>
        public string? ResponseField { get; set; }

        /// <summary>
        /// Gets or sets the name of the detail object associated with this record.
        /// </summary>
        public string? DetailObjectName { get; set; }

        /// <summary>
        /// the name of the field in the header (parent) database table.
        /// </summary>
        public string? TableFieldName { get; set; }

        /// <summary>
        /// the identifier of the detail (child) table in the database schema.
        /// </summary>
        public int? DetailTableId { get; set; }

        /// <summary>
        /// the list of detail entity identifiers for multi-entity mapping scenarios.
        /// </summary>
        public List<int>? DetailEntityId { get; set; }

        /// <summary>
        /// the name of the field in the detail (child) database table.
        /// </summary>
        public string? DetailTableFieldName { get; set; }

        /// <summary>
        ///  the default value to be used when mapping to header table fields if the REST response field is null or empty.
        /// </summary>
        public string? HeaderTableFieldDefaultValue { get; set; }

        /// <summary>
        /// the default value to be used when mapping to detail table fields if the REST response field is null or empty.
        /// </summary>
        public string? DetailTableFieldDefaultValue { get; set; }

        /// <summary>
        ///  the entity identifier representing the header (parent) table in the database.
        /// </summary>
        public int? Entity { get; set; }

        /// <summary>
        /// the unique identifier for the field definition in the database schema.
        /// </summary>
        public int? fieldId { get; set; }

        /// <summary>
        /// JSON key extracted from REST API response for field mapping analysis.
        /// </summary>
        public string? JsonKey { get; set; }

        /// <summary>
        ///  the name of the header (parent) table in the database.
        /// </summary>
        public string? TableName { get; set; }

        /// <summary>
        ///  the name of the detail (child) table in the database.
        /// </summary>
        public string? DetailTableName { get; set; }

        /// <summary>
        ///  the display name of the entity for UI purposes.
        /// </summary>
        public string? EntityName { get; set; }

        /// <summary>
        ///   field identifier from the header (parent) table for mapping.
        /// </summary>
        public int? EntityFieldId { get; set; }

        /// <summary>
        /// field identifier from the detail (child) table for mapping.
        /// </summary>
        public int? DetailEntityFieldId { get; set; }

    }

}

