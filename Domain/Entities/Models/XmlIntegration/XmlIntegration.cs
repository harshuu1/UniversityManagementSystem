using System;
using System.ComponentModel.DataAnnotations;
using Entities.Enums;
using Entities.Models;

namespace Entities.Models.XmlIntegration
{
    public class XmlIntegration:CommonFields
    {
        public int Id { get; set; }

        // ===== Header Configuration Fields =====
       // [Required]
        public string? Name { get; set; } = default!; // Integration Name (required)

        public string? Description { get; set; } = default!; // Integration Description (required)

        //[Required]
        public string? SftpFolder { get; set; } = default!; // SFTP Folder (required)

       // [Required]
        public string? FileName { get; set; } = default!; // File Name (required)

        public bool TaskEnabled { get; set; } // Task Enabled checkbox

        public string? FtpHostName { get; set; } // FTP Host Name
        public string? FtpUserName { get; set; } // FTP User Name
        public string? FtpPasswordOrKeyFile { get; set; } // FTP Password or key file

        // ===== Task Scheduling Fields =====
       
        public DateTime? StartDate { get; set; } // Start Date/Time
        public DateTime? EndDate { get; set; } // End Condition (specific date)
        public string? RecurrenceRule { get; set; } // Daily / Weekly / Interval Rule
        public string? RecurrenceRuleForProcess { get; set; } 

        // ===== System / Audit Fields =====
        public DateTime? CreatedAt { get; set; } // Auto set on insert
        public DateTime? ModifiedAt { get; set; } // Auto set on update
        public ExportFolderLocation? LocationType { get; set; } // Auto set on update
        public string? NetworkFolder { get; set; } // Auto set on update
        public int? HeaderEntity { get; set; } // Auto set on update

        //public int? EntityId { get; set; } // From TableDefination.Id
        //public string? EntityName { get; set; } // From TableDefination.Name
    }


    public class XmlIntegrationDetail : CommonFields
    {
        public int? ID { get; set; }
        public int HeaderConfigurationID { get; set; }

        public required string? FileFieldName { get; set; }

        public int? FieldDefinitionID { get; set; }

        public string? FieldDefinationName { get; set; }

        public int? EntityId { get; set; } // From TableDefination.Id
        public int? DetailEntity { get; set; } // From TableDefination.Id
        public List<int>? DetailEntityId { get; set; } // From TableDefination.Id
        public string? DetailEntityName { get; set; } // From TableDefination.Id
        public int? DetailFieldId { get; set; } // From TableDefination.Id
        public string? EntityName { get; set; } // From TableDefination.Name
        public string? DetailFieldName { get; set; } // From TableDefination.Name

    }
}
