using Entities.Enums;

namespace DTOs.XmlIntegration
{
    public class XmlIntegrationDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? SftpFolder { get; set; }
        public string? FileName { get; set; }
        public bool TaskEnabled { get; set; }
        public string? FtpHostName { get; set; }
        public string? FtpUserName { get; set; }
        public string? FtpPasswordOrKeyFile { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? RecurrenceRule { get; set; }
        public ExportFolderLocation? LocationType { get; set; }
        public string? NetworkFolder { get; set; }
        public int? HeaderEntity { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
