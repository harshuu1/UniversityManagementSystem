namespace DTOs.XmlIntegration
{
    public class EntityDto
    {
        public int EntityId { get; set; }
        public string? EntityName { get; set; }
    }

    public class FieldDto
    {
        public int FieldDefinitionID { get; set; }
        public string? FieldDefinationName { get; set; }
        public int? EntityId { get; set; }
    }

    public class DetailTableDto
    {
        public int DetailEntity { get; set; }
        public int Entity { get; set; }
        public int ParentTableId { get; set; }
        public string? DetailEntityName { get; set; }
        public string? EntityName { get; set; }
    }

    public class DetailEntityDto
    {
        public int? DetailEntity { get; set; }
    }
}
