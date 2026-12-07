namespace Entities.Models.Report
{
    public class ReportItemModel
    {
        /// <summary> The unique ID of the report.</summary>
        public int ID { get; set; }

        /// <summary> The name of the report.</summary>
        public string? Name { get; set; }

        /// <summary> The description of the report.</summary>
        public string? Description { get; set; }

        /// <summary> The file name associated with the report.</summary>
        public string? FileName { get; set; }

        /// <summary> The report category ID.</summary>
        public int? ReportCategoryId { get; set; }
    }
}
