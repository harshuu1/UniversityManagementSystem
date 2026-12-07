using Entities.Enums;

namespace Entities.Models.FileIntegration
{
    public class FileIntegrationHeaderModel : CommonFields
    {
        /// <summary> The unique identifier of the Integration. </summary>
        public int ID { get; set; }

        /// <summary> The name assigned to this Integration. </summary>
        public required string Name { get; set; }

        /// <summary> A brief description explaining the purpose or effect of the Integration. </summary>
        public string? Description { get; set; }

        /// <summary> The SFTP folder path used for this Integration. </summary>
        public string? SFTPFolder { get; set; }

        /// <summary> The network folder path associated with this Integration. </summary>
        public string? NetworkFolder { get; set; }

        /// <summary> The expected file name to be processed in this Integration. </summary>
        public string? FileName { get; set; }

        /// <summary> The date when this Integration should start executing. </summary>
        public DateTime? StartDate { get; set; }

        /// <summary> The date when this Integration should stop executing. </summary>
        public DateTime? EndDate { get; set; }

        /// <summary> The recurrence rule defining how frequently this Integration runs. </summary>
        public string? RecurrenceRule { get; set; }

        /// <summary> Indicates whether this Integration runs throughout the entire day. </summary>
        public bool? IsAllDay { get; set; }

        /// <summary> Indicates whether the Integration task is enabled and allowed to execute. </summary>
        public bool TaskEnabled { get; set; }

        /// <summary> The SFTP host name used to establish a connection. </summary>
        public string? SFTPHostName { get; set; }

        /// <summary> The SFTP username required for authentication. </summary>
        public string? SFTPUserName { get; set; }

        /// <summary> The SFTP password required for authentication. </summary>
        public string? SFTPPassword { get; set; }

        /// <summary> The recurrence rule defining how often files are processed. </summary>
        public string? RecurrenceRuleForProcess { get; set; }

        /// <summary> The delimiter character used to parse file content. </summary>
        public string? DelimiterCharacter { get; set; }

        /// <summary> The system-defined start time for this Integration. </summary>
        public DateTime? System_StartTime { get; set; }

        /// <summary> The system-defined end time for this Integration. </summary>
        public DateTime? System_EndTime { get; set; }

        /// <summary> The identifier of the associated Entity. </summary>
        public int? Entity { get; set; }

        /// <summary> The identifier of the associated SQL query. </summary>
        public int? QueryId { get; set; }

        /// <summary> The title used for the scheduled task created by this Integration. </summary>
        public string? TaskTitle { get; set; }

        /// <summary> The description used for the scheduled task created by this Integration. </summary>
        public string? TaskDescription { get; set; }

        /// <summary> Determines the direction of Integration (Import/Export). </summary>
        public int? DirectionType { get; set; }

        /// <summary> Specifies the file type used during export operations. </summary>
        public string? ExportFileType { get; set; }

        /// <summary> The time interval (in minutes) used for repeated execution. </summary>
        public int? IncrementsTime { get; set; }

        /// <summary> The name of the associated entity. </summary>
        public string? EntityName { get; set; }

        /// <summary> Indicates the export folder location type. </summary>
        public ExportFolderLocation? ExportFolderLocationType { get; set; }

        /// <summary> The identifier of the email template used for notifications. </summary>
        public int? EmailTemplateID { get; set; }

        /// <summary> The date and time when this Integration last executed. </summary>
        public DateTime? LastRun { get; set; }

        public ExportFileType? FileType { get; set; }


        public class FileColumnsRequest
        {
            /// <summary> The name of the file for which columns are requested. </summary>
            public string? FileName { get; set; }

            /// <summary> The network folder path where the file is located. </summary>
            public string? NetworkFolder { get; set; }

            /// <summary> The SFTP folder path where the file is stored. </summary>
            public string? SFTPFolder { get; set; }

            /// <summary> The SFTP host name used to locate the file. </summary>
            public string? SFTPHostName { get; set; }

            /// <summary> The SFTP username required for file access. </summary>
            public string? SFTPUserName { get; set; }

            /// <summary> The SFTP password required for file access. </summary>
            public string? SFTPPassword { get; set; }

            /// <summary> The name of the Integration requesting the columns. </summary>
            public IntegrationName IntegrationName { get; set; }
        }

    }
}
