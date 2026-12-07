namespace Entities.Models.FieldPermission
{
    public static class FieldAccessLevel
    {
        public const string Editable = "Editable";
        public const string ReadOnly = "ReadOnly";
        public const string Hidden = "Hidden";
    }

    public class FieldRoleMappingModel
    {
        public int Id { get; set; }
        public int TableId { get; set; }
        public int? FormId { get; set; }
        public int FieldId { get; set; }
        public string TableName { get; set; } = string.Empty;
        public string FieldName { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string AccessLevel { get; set; } = FieldAccessLevel.Editable;
    }
}
