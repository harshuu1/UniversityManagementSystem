using Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace DTOs.XmlIntegration
{
    public class XmlIntegrationHeaderDTO
    {
        /// <summary> The unique ID of XmlIntegration.</summary>
        public int Id { get; set; }
        /// <summary> The Name of XmlIntegration.</summary>
        public  string? Name { get; set; }

        /// <summary> The Description of XmlIntegration.</summary>
        public string? Description { get; set; }

        /// <summary> The SftpFolder path of XmlIntegration.</summary>
        public string? SftpFolder { get; set; }

        /// <summary> The FileName used in XmlIntegration.</summary>
        public string? FileName { get; set; }

        /// <summary> Indicates whether the XmlIntegration task is enabled.</summary>
        public bool TaskEnabled { get; set; }

        /// <summary> The FTP host name of XmlIntegration.</summary>
        public string? FtpHostName { get; set; }

        /// <summary> The FTP username of XmlIntegration.</summary>
        public string? FtpUserName { get; set; }

        /// <summary> The FTP password or key file used for authentication.</summary>
        public string? FtpPasswordOrKeyFile { get; set; }

        /// <summary> The StartDate of XmlIntegration task.</summary>
        public DateTime? StartDate { get; set; }

        /// <summary> The EndDate of XmlIntegration task.</summary>
        public DateTime? EndDate { get; set; }

        /// <summary> The RecurrenceRule of XmlIntegration.</summary>
        public string? RecurrenceRule { get; set; }
        public string? RecurrenceRuleForProcess { get; set; }

        /// <summary> The export folder location type.</summary>
        public ExportFolderLocation? LocationType { get; set; }

        /// <summary> The NetworkFolder path used for XmlIntegration.</summary>
        public string? NetworkFolder { get; set; }

        /// <summary> The HeaderEntity of XmlIntegration.</summary>
        public int? HeaderEntity { get; set; }
    }
}
