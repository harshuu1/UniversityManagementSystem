
namespace DTOs.FileIntegrations;

public class CreateDetailDTO
{
    public int? ID { get; set; }
    public int HeaderConfigurationID { get; set; }

    public string? FileFieldName { get; set; }

    public int? FieldDefinitionID { get; set; }

    public string? FieldDefinationName { get; set; }
    public string? QueryFieldName { get; set; }
}