namespace DTOs.DynamicMenu
{
    public class ReportCategoryDTO
    {
        // Unique identifier of the report category
        public int ID { get; set; }

        // Name of the report category
        public string? Name { get; set; }

        // Description/details of the report category
        public string? Description { get; set; }

        // Parent category ID (null if it is a root category)
        public int? ParentId { get; set; }

        // Parent category name (for display purposes)
        public string? ParentName { get; set; }
    }
}
