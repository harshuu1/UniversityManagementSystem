using Entities.Enums;
namespace DTOs.FileIntegrations;

public class UpdateHeaderDTO
{
    public int ID { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public string? SFTPFolder { get; set; }

    public string? NetworkFolder { get; set; }

    public string? FileName { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string? RecurrenceRule { get; set; }

    public bool TaskEnabled { get; set; }

    public string? SFTPHostName { get; set; }

    public string? SFTPUserName { get; set; }

    public string? SFTPPassword { get; set; }

    public string? RecurrenceRuleForProcess { get; set; }

    public string? DelimiterCharacter { get; set; }

    public int? Entity { get; set; }

    public int? QueryId { get; set; }

    public string? TaskTitle { get; set; }

    public string? TaskDescription { get; set; }

    public int? DirectionType { get; set; }

    public string? ExportFileType { get; set; }

    public string? EntityName { get; set; }

    public ExportFolderLocation? ExportFolderLocationType { get; set; }

    public ExportFileType? FileType { get; set; }

    public class SFTPCredentials
    {
        public int ID { get; set; }

        public string? SFTPHostName { get; set; }

        public string? SFTPUserName { get; set; }

        /// <summary> The password used for SFTP authentication. </summary>
        public string? SFTPPassword { get; set; }
    }

    public class FileColumnsRequest
    {
        public string? FileName { get; set; }

        public string? NetworkFolder { get; set; }

        public string? SFTPFolder { get; set; }

        public string? SFTPHostName { get; set; }

        public string? SFTPUserName { get; set; }

        public string? SFTPPassword { get; set; }

        public IntegrationName IntegrationName { get; set; }
    }
}