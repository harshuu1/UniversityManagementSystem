namespace DTOs.DynamicMenu
{
    public class ReportItemDTO
    {
        // Unique identifier of the report item
        public int ID { get; set; }

        // Display name of the report
        public string? Name { get; set; }

        // Description or summary of the report
        public string? Description { get; set; }

        // Physical or logical file name of the report
        public string? FileName { get; set; }

        // Related report category ID (null if not assigned)
        public int? ReportCategoryId { get; set; }
    }
}
