using System.ComponentModel.DataAnnotations;

namespace DTOs.ReportCategory
{
    public class ReportCategoryDto
    {
        /// <summary> The unique id of the ReportCategory.</summary>
        public int ID { get; set; }

        [Required(ErrorMessage = "Name is required")]
        /// <summary> The unique Name of the ReportCategory.</summary>
        public required string Name { get; set; }

        /// <summary> The Description of the ReportCategory.</summary>
        public string? Description { get; set; }

        /// <summary> The unique ParentId of the ReportCategory.</summary>
        public int? ParentId { get; set; }
    }
}
