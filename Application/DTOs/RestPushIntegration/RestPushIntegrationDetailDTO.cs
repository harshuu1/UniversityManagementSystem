namespace DTOs.RestPushIntegration
{
    public class RestPushIntegrationDetailDTO
    {
        /// <summary> The unique ID of RestPushIntegration detail.</summary>
        public int ID { get; set; }

        /// <summary> The HeaderID of RestPushIntegration.</summary>
        public int HeaderID { get; set; }

        /// <summary> The DetailFieldID of RestPushIntegration.</summary>
        public int? DetailFieldID { get; set; }

        public string? DetailObjectName { get; set; }

        /// <summary> The DetailEntityId of RestPushIntegration.</summary>
        public int? DetailEntityId { get; set; }

        /// <summary> The collection of DetailEntity IDs.</summary>
        public List<int>? DetailEntityCollection { get; set; } = null;

        /// <summary> The Request parameter used in push integration.</summary>
        public string? RequestParam { get; set; }

        /// <summary> Name of the associated header entity field. /// </summary
        public string? headerFieldName { get; set; }

        /// <summary> The Entity of RestPushIntegration.</summary>
        public int? Entity { get; set; }

        /// <summary> Name of the associated detail entity field. /// </summary
        public string? DetailFieldName { get; set; }

        /// <summary> The HeaderFieldID mapped with RestPushIntegration.</summary>
        public int? HeaderFieldID { get; set; }

        /// <summary> The QueryID associated with RestPushIntegration.</summary>
        public int? QueryID { get; set; }

        /// <summary> The QueryFieldName of RestPushIntegration.</summary>
        public string? QueryFieldName { get; set; }

        /// <summary> The FilterQuery applied to RestPushIntegration.</summary>
        public string? FilterQuery { get; set; }

        /// <summary> the identifier of the detail (child) table in the database schema.</summary>
        public int? DetailTableId { get; set; }

        /// <summary> The field name used in the detail query for mapping data.</summary>
        public string? DetailQueryFieldName { get; set; }

        /// <summary> The unique identifier of the detail (child) query. </summary>
        public int? DetailQueryID { get; set; }

        /// <summary> The display name of the detail (child) query. </summary>
        public string? DetailQueryName { get; set; }

        /// <summary> The identifier of the parent query associated with this detail query. </summary>
        public int? ParentqueryId { get; set; }

        /// <summary> A collection of detail query identifiers linked to the parent query. </summary>
        public List<int>? DetailQueryCollection { get; set; }
    }

    public class GetFieldsByTableIdDTO
    {
        /// <summary> The unique FieldId of the table.</summary>
        public int FieldId { get; set; }

        /// <summary> The field name of the main table.</summary>
        public string TableFieldName { get; set; } = string.Empty;

        /// <summary> The field name of the detail table.</summary>
        public string DetailTableFieldName { get; set; } = string.Empty;

        /// <summary> The TableId associated with fields.</summary>
        public int TableId { get; set; }
        /// <summary> Display name for UI.</summary>
        public string? DisplayName { get; set; } 
        /// <summary> Type id  </summary>
        public int? TypeId { get; set; } 
    }

    public class GetDetailTableDTO
    {
        /// <summary> The DetailTableId of RestPushIntegration.</summary>
        public int DetailTableId { get; set; }

        /// <summary> The Entity of the detail table.</summary>
        public int Entity { get; set; }

        /// <summary> The ParentTableId of the detail table.</summary>
        public int ParentTableId { get; set; }

        /// <summary> The DetailTableName of RestPushIntegration.</summary>
        public string DetailTableName { get; set; } = string.Empty;

        /// <summary> The HeaderTableName of RestPushIntegration.</summary>
        public string HeaderTableName { get; set; } = string.Empty;
    }

    public class GetAllDetailQueryDto
    {
        /// <summary> The identifier of the parent query associated with this detail query. </summary>
        public int? ParentqueryId { get; set; }

        /// <summary> Gets or sets the ID of the query used for retrieving detail data. </summary>
        public int? QueryID { get; set; }

        /// <summary> The unique identifier of the detail (child) query. </summary>
        public int? DetailQueryID { get; set; }

        /// <summary> The display name of the detail (child) query. </summary>
        public string? DetailQueryName { get; set; }


    }
}

