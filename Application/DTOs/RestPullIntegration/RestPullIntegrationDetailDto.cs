namespace DTOs.RestPullIntegration
{
    public class RestPullIntegrationDetailDto
    {
        /// <summary> The unique id of RestPullIntegration.</summary>
        public int ID { get; set; }

        /// <summary> The unique HeaderID of RestPullIntegration.</summary>
        public int? HeaderID { get; set; }

        /// <summary> The unique DetailEntityId of RestPullIntegration.</summary>
        public List<int>? DetailEntityId { get; set; }

        /// <summary> The Entity of RestPullIntegration.</summary>
        public int? Entity { get; set; }

        /// <summary> The ResponseField of RestPullIntegration.</summary>
        public string? ResponseField { get; set; }
        public string? TableFieldName { get; set; }

        public string? DetailObjectName { get; set; }

        /// <summary> The unique EntityFieldId of RestPullIntegration.</summary>
        public int? EntityFieldId { get; set; }

        /// <summary> The unique DetailEntityFieldId of RestPullIntegration.</summary>
        public int? DetailEntityFieldId { get; set; }
        public string? DetailTableFieldName { get; set; }

        /// <summary> The HeaderTableFieldDefaultValue of RestPullIntegration.</summary>
        public string? HeaderTableFieldDefaultValue { get; set; }

        /// <summary> The DetailTableFieldDefaultValue of RestPullIntegration.</summary>
        public string? DetailTableFieldDefaultValue { get; set; }

        /// <summary> The DetailTableId of RestPullIntegration.</summary>
        public int? DetailTableId { get; set; }
    }

    public class GetFieldsByTableIdDTO
    {
        /// <summary> The unique FieldId of RestPullIntegration.</summary>
        public int FieldId { get; set; }

        /// <summary> The TableFieldName of RestPullIntegration.</summary>
        public string TableFieldName { get; set; } = string.Empty;

        /// <summary> The DetailTableFieldName of RestPullIntegration.</summary>
        public string DetailTableFieldName { get; set; } = string.Empty;

        /// <summary> The TableId of RestPullIntegration.</summary>
        public int TableId { get; set; }
    }
    public class GetDetailTableDTO
    {
        /// <summary> The DetailTableId of RestPullIntegration.</summary>
        public int DetailTableId { get; set; }

        /// <summary> The Entity of RestPullIntegration.</summary>
        public int Entity { get; set; }

        /// <summary> The ParentTableId of RestPullIntegration.</summary>
        public int ParentTableId { get; set; }

        /// <summary> The DetailTableName of RestPullIntegration.</summary>
        public string DetailTableName { get; set; } = string.Empty;

        /// <summary> The HeaderTableName of RestPullIntegration.</summary>
        public string HeaderTableName { get; set; } = string.Empty;
    }
}
