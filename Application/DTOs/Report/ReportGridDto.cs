using Entities.Enums;

namespace DTOs.Report
{
    public class ReportGridDto
    {
        public int ID { get; set; }
        public required string Name { get; set; }
        public ReportType? ReportType { get; set; }
        public string? fileName { get; set; }
        public string? categoryName { get; set; }
    }
}
