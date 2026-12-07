namespace Entities.Models.FieldDefination
{
    public class FieldDefinationModel
    {     /// <summary> Unique Identifier  of the field.</summary>
        public int? Id { get; set; }
        /// <summary> name of the field.</summary>
        public string? Name { get; set; }
        /// <summary> Name of the section in which the field is located.</summary>
        public string? SectionName { get; set; }
        /// <summary> name of the field.</summary>
        public string? FieldName { get; set; }
        /// <summary> The ID representing the data type of the field.</summary>
        public int TypeId { get; set; }
        /// <summary> The name of the field's data type.</summary>
        public string? TypeName { get; set; }
        /// <summary> size of the field.</summary>
        public int? Length { get; set; }
        /// <summary> Indicates whether the maximum allowed length should be used (e.g., varchar(MAX)).</summary>
        public bool Max { get; set; }
        /// <summary> The total number of digits (used in decimal fields).</summary>
        public int? Precision { get; set; }
        /// <summary> The number of digits after the decimal point (used in decimal fields).</summary>
        public int? Scale { get; set; }
        /// <summary> The ID of the table to which this field belongs.</summary>
        public int? TableId { get; set; }
        /// <summary> If the field is a foreign key, this is the ID of the referenced/source table.</summary>
        public int? SourceTableId { get; set; }
        /// <summary> Name of the source table (for foreign key).</summary>
        public string? SourceTableName { get; set; }
        /// <summary> Name of the text field from the source table.</summary>
        public string? TextFieldName { get; set; }
        /// <summary> ID of the text field from the source table.</summary>
        public int? TextFieldId { get; set; }
        /// <summary> ID of the value field from the source table.</summary>
        public int? ValueId { get; set; }
        /// <summary> ID of the section or group in the form layout this field belongs to.</summary>
        public int? SectionId { get; set; }
        /// <summary> Indicates whether this field is required.</summary>
        public bool Mandatory { get; set; }
        /// <summary> ID of the parent field.</summary>
        public int? ParentFieldId { get; set; }
        /// <summary> display name shown in the UI for this field.</summary>
        public string? DisplayName { get; set; }
        public string? ParentFieldName { get; set; }
        public string? ParentSourceTblName { get; set; }
        public string? SourceHeaderTableName { get; set; }

        /// <summary> A description  for the field, used for documentation or help text.</summary>
        public string? Description { get; set; }

        /// <summary> Field Type Name.</summary>
        public string? FieldTypeName { get; set; }

        /// <summary> ID of the value field from the FilterBy.</summary>
        public string? FilterBy { get; set; }

        // <summary> IsLazyLoaded </summary>
        public bool IsLazyLoaded { get; set; }

        // <summary> IsMultiColumn </summary>
        public bool? IsMultiColumn { get; set; }

        // <summary> SourceFieldNames </summary>
        public string? SourceFieldNames { get; set; }

        // <summary> SourceFieldIds </summary>
        public string? SourceFieldIds { get; set; }

        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
        public decimal? SmallStep { get; set; }
        public decimal? LargeStep { get; set; }
        public string? SwitchLabel1 { get; set; }
        public string? SwitchLabel2 { get; set; }

        public string? ToolTip { get; set; }
        public string? Link { get; set; }
        public string? LinkName { get; set; }

        public decimal? Orientation { get; set; }
        public bool ShowButton { get; set; }
    }
}
