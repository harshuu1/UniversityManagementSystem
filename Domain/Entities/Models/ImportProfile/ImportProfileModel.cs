using Entities.Enums;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Text.Json;

namespace Entities.Models.ImportProfile
{
    public class ImportProfileModel : CommonFields
    {
        /// <summary>
        /// Primary identifier of the import profile.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Display name of the import profile.
        /// </summary>
        public string? ImportProfileName { get; set; }

        /// <summary>
        /// Associated table identifier for this profile.
        /// </summary>
        public int TableId { get; set; }

        /// <summary>
        /// Name of the menu under which the profile is listed.
        /// </summary>
        public string? MenuName { get; set; }

        /// <summary>
        /// Menu identifier associated with the profile.
        /// </summary>
        public int MenuId { get; set; }

        /// <summary>
        /// Profile name used specifically for downloads (Excel/CSV, etc.).
        /// </summary>
        [JsonProperty(Order = 100)]
        public string? Name { get; set; }

        /// <summary>
        /// Collection of fields mapped to this import profile.
        /// </summary>
        public List<ImportProfileFieldModel> ProfileFields { get; set; }
            = new List<ImportProfileFieldModel>();
    }

    public class ImportProfileFieldModel : CommonFields
    {
        /// <summary>
        /// Primary identifier of the field mapping.
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// Identifier of the parent import profile.
        /// </summary>
        public int ProfileId { get; set; }

        /// <summary>
        /// Identifier of the associated field definition.
        /// </summary>
        public int FieldId { get; set; }

        /// <summary>
        /// Display name of the field.
        /// </summary>
        public string? FieldName { get; set; }

        /// <summary>
        /// UI tab index or ordering number of this field.
        /// </summary>
        public int? TabIndex { get; set; }

        /// <summary>
        /// Optional name of the source table used for dropdown or lookup fields.
        /// </summary>
        public string? SourceTableName { get; set; }

        /// <summary>
        /// Field name to be used as text in dropdown or lookup fields.
        /// </summary>
        public string? TextFieldName { get; set; }

        /// <summary>
        /// Enumeration representing the type of the field.
        /// </summary>
        public FieldTypeEnum? FieldType { get; set; }
    }

    public class ImporterModel : CommonFields
    {
        /// <summary>
        /// Primary identifier of the import profile map entry.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Parent import profile identifier.
        /// </summary>
        public int ProfileId { get; set; }

        /// <summary>
        /// File storage path for the uploaded profile file.
        /// </summary>
        public string? ProfilePath { get; set; }

        /// <summary>
        /// Status identifier representing the processing state of the file.
        /// </summary>
        public int StatusId { get; set; }

        /// <summary>
        /// Human-readable status name.
        /// </summary>
        public string? StatusName { get; set; }

        /// <summary>
        /// Main uploaded file content in byte format.
        /// </summary>
        public byte[]? FileContent { get; set; }

        /// <summary>
        /// File content for rejected data, if any.
        /// </summary>
        public byte[]? RejectFileContent { get; set; }

        /// <summary>
        /// Original file name of the uploaded file.
        /// </summary>
        public string? FileName { get; set; }

        /// <summary>
        /// Optional import profile reference ID.
        /// </summary>
        public int? ImportProfileId { get; set; }

        /// <summary>
        /// Form file used for file uploads (Excel/CSV).
        /// </summary>
        public IFormFile? FormFile { get; set; }

        /// <summary>
        /// Processing start date for the file.
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Processing end date for the file.
        /// </summary>
        public DateTime? EndDate { get; set; }
    }
    public enum ExcludedFieldTypes
    {
        captcha,
        Image,
        Signature,
        Varbinary,
        RichTextEditor,
        Hyperlink
    }
}
