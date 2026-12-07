namespace Entities.Models.FileIntegration;

public class FileIntegrationDetailModel : CommonFields
{
    /// <summary> The unique identifier of the file integration detail record. </summary>
    public int? ID { get; set; }

    /// <summary> The identifier of the associated file integration header configuration. </summary>
    public int HeaderConfigurationID { get; set; }

    /// <summary> The name of the field in the file to be mapped. </summary>
    public string? FileFieldName { get; set; }

    /// <summary> The identifier of the field definition this file field maps to. </summary>
    public int? FieldDefinitionID { get; set; }

    /// <summary> The name of the field definition associated with this file field. </summary>
    public string? FieldDefinationName { get; set; }

    /// <summary> The name of the corresponding field in the database or query. </summary>
    public string? QueryFieldName { get; set; }
}